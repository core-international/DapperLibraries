using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using Isam.Data.IsamClient;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Isam.DbContexts.FoxPro;

/// <summary>
/// An <see cref="IsamDapperContext" /> over FoxPro tables: a directory of <c>.dbf</c> files, or a <c>.dbc</c>
/// database that names them.
/// </summary>
/// <remarks>
/// Unlike dBASE, FoxPro has a column that keeps a time of day, so this context's dialect maps
/// <see cref="System.DateTime" /> onto it - see <see cref="FoxProDatabaseModelTypes" />.
/// </remarks>
public class FoxProDapperContext : IsamDapperContext
{
    /// <summary>The FoxPro dialects the provider writes. <see cref="FoxPro26" /> is the default, as in Jet and ACE.</summary>
    public const string FoxPro26 = "FoxPro 2.6";

    /// <summary>Visual FoxPro: null flags, <c>.fpt</c> memos, and a <c>.dbc</c> database container.</summary>
    public const string VisualFoxPro = "Visual FoxPro";

    public FoxProDapperContext()
        : this(ConfiguredSettings)
    {
    }

    public FoxProDapperContext(DapperConnectionStringSettings? alias)
        : base(new FoxProProviderFactory(), alias)
    {
    }

    public FoxProDapperContext(IConfiguration? configuration = null)
        : base(new FoxProProviderFactory(), configuration)
    {
    }

    /// <summary>
    /// The connection string for FoxPro tables.
    /// </summary>
    /// <param name="dataSource">The directory holding the <c>.dbf</c> files, or a <c>.dbc</c> database.</param>
    /// <param name="dialect">One of <see cref="FoxPro26" />, <see cref="VisualFoxPro" />. A <c>.dbc</c> needs
    /// <see cref="VisualFoxPro" />.</param>
    /// <param name="configure">Anything else to set on the connection string.</param>
    public static string ConnectionStringFor(string dataSource, string dialect = FoxPro26,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return IsamConnectionString.ForIsamName(dataSource, dialect, configure);
    }

    /// <summary>A context over the FoxPro tables in <paramref name="directory" />.</summary>
    public static FoxProDapperContext ForDirectory(string directory, string dialect = FoxPro26,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new FoxProDapperContext(SettingsFor(ConnectionStringFor(directory, dialect, configure)));
    }

    /// <summary>
    /// A context over the tables of a Visual FoxPro <c>.dbc</c> database. The provider does not create the
    /// database itself, no more than the Visual FoxPro provider does.
    /// </summary>
    public static FoxProDapperContext ForDatabase(string databaseFile,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new FoxProDapperContext(SettingsFor(ConnectionStringFor(databaseFile, VisualFoxPro, configure)));
    }

    /// <summary>Registers this context for the FoxPro tables in <paramref name="directory" />.</summary>
    public static IContextCreator UseDirectory(string directory, string dialect = FoxPro26,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return Use(ConnectionStringFor(directory, dialect, configure), ProviderName);
    }

    public new static IContextCreator Use() => Use(EnsureCreator());

    public new static IContextCreator Use(IContextCreator contextCreator) =>
        Register(contextCreator, settings => new FoxProDapperContext(settings));

    public new static IContextCreator Use(string connectionString, string providerName) =>
        Register(connectionString, providerName, settings => new FoxProDapperContext(settings));

    public new static IContextCreator UseOnce() => Once(Use());

    public new static IContextCreator UseOnce(IContextCreator contextCreator) => Once(Use(contextCreator));

    public new static IContextCreator UseOnce(string connectionString, string providerName) =>
        Once(Use(connectionString, providerName));
}
