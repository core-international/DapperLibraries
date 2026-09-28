using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using Isam.Data.IsamClient;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Isam.DbContexts.Lotus;

/// <summary>
/// An <see cref="IsamDapperContext" /> over Lotus 1-2-3 worksheets: a directory of <c>.wk*</c> files, each one a
/// table named without its extension, or a single worksheet.
/// </summary>
/// <remarks>
/// The provider reads and writes WK1. A WK3 or WK4 file is refused with the version it declares, rather than
/// being read approximately.
/// </remarks>
public class LotusDapperContext : IsamDapperContext
{
    public LotusDapperContext()
    {
    }

    public LotusDapperContext(DapperConnectionStringSettings? alias) : base(alias)
    {
    }

    public LotusDapperContext(IConfiguration? configuration = null) : base(configuration)
    {
    }

    /// <summary>
    /// The connection string for a Lotus source, written with the typed <c>Format</c> keyword as Jet and ACE
    /// accept it for this format.
    /// </summary>
    /// <param name="dataSource">A directory of <c>.wk*</c> files, or one worksheet file.</param>
    /// <param name="configure">Anything else to set on the connection string.</param>
    public static string ConnectionStringFor(string dataSource,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return IsamConnectionString.ForFormat(dataSource, IsamFormat.Lotus, configure);
    }

    /// <summary>A context over the worksheets in <paramref name="directory" />.</summary>
    public static LotusDapperContext ForDirectory(string directory,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new LotusDapperContext(SettingsFor(ConnectionStringFor(directory, configure)));
    }

    /// <summary>A context over one worksheet file.</summary>
    public static LotusDapperContext ForWorksheet(string worksheetFile,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new LotusDapperContext(SettingsFor(ConnectionStringFor(worksheetFile, configure)));
    }

    /// <summary>Registers this context for the worksheets in <paramref name="dataSource" />.</summary>
    public static IContextCreator UseSource(string dataSource,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return Use(ConnectionStringFor(dataSource, configure), ProviderName);
    }

    public new static IContextCreator Use() => Use(EnsureCreator());

    public new static IContextCreator Use(IContextCreator contextCreator) =>
        Register(contextCreator, settings => new LotusDapperContext(settings));

    public new static IContextCreator Use(string connectionString, string providerName) =>
        Register(connectionString, providerName, settings => new LotusDapperContext(settings));

    public new static IContextCreator UseOnce() => Once(Use());

    public new static IContextCreator UseOnce(IContextCreator contextCreator) => Once(Use(contextCreator));

    public new static IContextCreator UseOnce(string connectionString, string providerName) =>
        Once(Use(connectionString, providerName));
}
