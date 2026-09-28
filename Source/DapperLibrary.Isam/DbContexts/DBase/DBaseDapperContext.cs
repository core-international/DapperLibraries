using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using Isam.Data.IsamClient;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Isam.DbContexts.DBase;

/// <summary>
/// An <see cref="IsamDapperContext" /> over a directory of dBASE tables: every <c>.dbf</c> in it is a table,
/// with <c>.dbt</c> memos beside it.
/// </summary>
/// <remarks>
/// The dialect is the shared one. What dBASE cannot do it cannot do through any dialect: one numeric field type
/// (so a number reads back as a decimal), a date-only <c>D</c> field, and no primary key for ADO.NET to generate
/// an UPDATE from.
/// </remarks>
public class DBaseDapperContext : IsamDapperContext
{
    /// <summary>The dBASE versions the provider writes. <see cref="DBaseIV" /> is the default, as in Jet and ACE.</summary>
    public const string DBaseIV = "dBASE IV";

    public const string DBaseIII = "dBASE III";
    public const string DBase5 = "dBASE 5.0";

    public DBaseDapperContext()
    {
    }

    public DBaseDapperContext(DapperConnectionStringSettings? alias) : base(alias)
    {
    }

    public DBaseDapperContext(IConfiguration? configuration = null) : base(configuration)
    {
    }

    /// <summary>
    /// The connection string for a directory of dBASE tables.
    /// </summary>
    /// <param name="directory">The directory holding the <c>.dbf</c> files.</param>
    /// <param name="version">The dBASE version, one of <see cref="DBaseIV" />, <see cref="DBaseIII" />,
    /// <see cref="DBase5" />.</param>
    /// <param name="configure">Anything else to set on the connection string - read-only, locking, code page.</param>
    public static string ConnectionStringFor(string directory, string version = DBaseIV,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return IsamConnectionString.ForIsamName(directory, version, configure);
    }

    /// <summary>A context over the dBASE tables in <paramref name="directory" />.</summary>
    public static DBaseDapperContext ForDirectory(string directory, string version = DBaseIV,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new DBaseDapperContext(SettingsFor(ConnectionStringFor(directory, version, configure)));
    }

    /// <summary>Registers this context for the dBASE tables in <paramref name="directory" />.</summary>
    public static IContextCreator UseDirectory(string directory, string version = DBaseIV,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return Use(ConnectionStringFor(directory, version, configure), ProviderName);
    }

    public new static IContextCreator Use() => Use(EnsureCreator());

    public new static IContextCreator Use(IContextCreator contextCreator) =>
        Register(contextCreator, settings => new DBaseDapperContext(settings));

    public new static IContextCreator Use(string connectionString, string providerName) =>
        Register(connectionString, providerName, settings => new DBaseDapperContext(settings));

    public new static IContextCreator UseOnce() => Once(Use());

    public new static IContextCreator UseOnce(IContextCreator contextCreator) => Once(Use(contextCreator));

    public new static IContextCreator UseOnce(string connectionString, string providerName) =>
        Once(Use(connectionString, providerName));
}
