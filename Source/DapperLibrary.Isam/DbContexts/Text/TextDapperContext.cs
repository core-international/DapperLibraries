using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using Isam.Data.IsamClient;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Isam.DbContexts.Text;

/// <summary>
/// An <see cref="IsamDapperContext" /> over a directory of text files: each <c>.csv</c>, <c>.txt</c>,
/// <c>.tab</c> or <c>.asc</c> in it is a table, typed by <c>schema.ini</c> when there is one.
/// </summary>
public class TextDapperContext : IsamDapperContext
{
    /// <summary>The ISAM name of the text format.</summary>
    public const string IsamName = "Text";

    public TextDapperContext()
    {
    }

    public TextDapperContext(DapperConnectionStringSettings? alias) : base(alias)
    {
    }

    public TextDapperContext(IConfiguration? configuration = null) : base(configuration)
    {
    }

    /// <summary>
    /// The connection string for a directory of text tables.
    /// </summary>
    /// <param name="directory">The directory holding the files.</param>
    /// <param name="settings">
    /// The text-format settings that follow the ISAM name, such as <c>FMT=TabDelimited</c>,
    /// <c>FMT=Delimited(;)</c>, <c>FMT=FixedLength</c> or <c>CharacterSet=65001</c>. Several are separated by
    /// semicolons. Left out, the provider reads the file as Jet and ACE do.
    /// </param>
    /// <param name="configure">Anything else to set on the connection string.</param>
    public static string ConnectionStringFor(string directory, string? settings = null,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        var isam = string.IsNullOrEmpty(settings) ? IsamName + ";" : IsamName + ";" + settings;
        return IsamConnectionString.ForIsamName(directory, isam, configure);
    }

    /// <summary>A context over the text tables in <paramref name="directory" />.</summary>
    public static TextDapperContext ForDirectory(string directory, string? settings = null,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new TextDapperContext(SettingsFor(ConnectionStringFor(directory, settings, configure)));
    }

    /// <summary>Registers this context for the text tables in <paramref name="directory" />.</summary>
    public static IContextCreator UseDirectory(string directory, string? settings = null,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return Use(ConnectionStringFor(directory, settings, configure), ProviderName);
    }

    public new static IContextCreator Use() => Use(EnsureCreator());

    public new static IContextCreator Use(IContextCreator contextCreator) =>
        Register(contextCreator, settings => new TextDapperContext(settings));

    public new static IContextCreator Use(string connectionString, string providerName) =>
        Register(connectionString, providerName, settings => new TextDapperContext(settings));

    public new static IContextCreator UseOnce() => Once(Use());

    public new static IContextCreator UseOnce(IContextCreator contextCreator) => Once(Use(contextCreator));

    public new static IContextCreator UseOnce(string connectionString, string providerName) =>
        Once(Use(connectionString, providerName));
}
