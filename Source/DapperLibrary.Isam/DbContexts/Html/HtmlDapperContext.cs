using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using Isam.Data.IsamClient;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Isam.DbContexts.Html;

/// <summary>
/// An <see cref="IsamDapperContext" /> over the tables of one HTML document: each <c>&lt;table&gt;</c> in it,
/// named by its <c>&lt;caption&gt;</c> where it has one and <c>Table</c>, <c>Table1</c>, … where it has not.
/// </summary>
/// <remarks>
/// The data source is a file, not a directory as it is in Jet and ACE. Writing regenerates the document, so one
/// holding more than its tables opens read-only, and the document has to exist: the provider adds tables to a
/// page rather than inventing the page.
/// </remarks>
public class HtmlDapperContext : IsamDapperContext
{
    public HtmlDapperContext()
    {
    }

    public HtmlDapperContext(DapperConnectionStringSettings? alias) : base(alias)
    {
    }

    public HtmlDapperContext(IConfiguration? configuration = null) : base(configuration)
    {
    }

    /// <summary>
    /// The connection string for an HTML document, written with the typed <c>Format</c> keyword as Jet and ACE
    /// accept it for this format.
    /// </summary>
    /// <param name="documentFile">The <c>.htm</c> or <c>.html</c> file.</param>
    /// <param name="configure">Anything else to set on the connection string.</param>
    public static string ConnectionStringFor(string documentFile,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return IsamConnectionString.ForFormat(documentFile, IsamFormat.Html, configure);
    }

    /// <summary>A context over the tables of <paramref name="documentFile" />.</summary>
    public static HtmlDapperContext ForDocument(string documentFile,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new HtmlDapperContext(SettingsFor(ConnectionStringFor(documentFile, configure)));
    }

    /// <summary>Registers this context for the tables of <paramref name="documentFile" />.</summary>
    public static IContextCreator UseDocument(string documentFile,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return Use(ConnectionStringFor(documentFile, configure), ProviderName);
    }

    public new static IContextCreator Use() => Use(EnsureCreator());

    public new static IContextCreator Use(IContextCreator contextCreator) =>
        Register(contextCreator, settings => new HtmlDapperContext(settings));

    public new static IContextCreator Use(string connectionString, string providerName) =>
        Register(connectionString, providerName, settings => new HtmlDapperContext(settings));

    public new static IContextCreator UseOnce() => Once(Use());

    public new static IContextCreator UseOnce(IContextCreator contextCreator) => Once(Use(contextCreator));

    public new static IContextCreator UseOnce(string connectionString, string providerName) =>
        Once(Use(connectionString, providerName));
}
