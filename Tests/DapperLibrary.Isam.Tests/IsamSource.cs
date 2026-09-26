using DapperLibrary.Configuration;
using DapperLibrary.Isam.DbContexts;
using Isam.Data.IsamClient;

namespace DapperLibrary.Isam.Tests;

/// <summary>
/// A private, throwaway ISAM source: a temp directory whose files are the tables, or one document inside it.
/// The connection-string tail is what picks the format, exactly as it does for a consumer.
/// </summary>
internal sealed class IsamSource : IDisposable
{
    public const string ConnectionStringName = "IsamConnectionString";

    /// <summary>The connection-string tails of the formats this package serves, as a consumer writes them.</summary>
    public const string DBase = "Extended Properties=\"dBASE IV;\"";
    public const string FoxPro = "Extended Properties=\"FoxPro 2.6;\"";
    public const string Text = "Extended Properties=\"Text;\"";
    public const string Lotus = "Format=Lotus";
    public const string Html = "Format=Html";

    public string Path { get; } =
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dapper-isam-tests", Guid.NewGuid().ToString("N"));

    public string ConnectionString { get; }

    /// <summary>A directory source: every table is a file in it.</summary>
    public IsamSource(string extra = DBase)
    {
        Directory.CreateDirectory(Path);
        ConnectionString = "Data Source=" + Path + ";" + extra;
    }

    private IsamSource(string fileName, string extra, string? initialContent)
    {
        Directory.CreateDirectory(Path);
        var file = System.IO.Path.Combine(Path, fileName);
        if (initialContent != null)
        {
            File.WriteAllText(file, initialContent);
        }

        ConnectionString = "Data Source=" + file + ";" + extra;
    }

    /// <summary>
    /// An HTML document source. The provider writes tables into an existing document rather than inventing one,
    /// so the file starts out as an empty page.
    /// </summary>
    public static IsamSource HtmlDocument() =>
        new("page.html", Html, "<html><body></body></html>");

    /// <summary>A single Lotus worksheet rather than a directory of them.</summary>
    public static IsamSource LotusWorksheet() => new("TestTable.wk1", Lotus, null);

    public IsamDapperContext CreateContext()
    {
        return new IsamDapperContext(new DapperConnectionStringSettings(ConnectionStringName,
            ConnectionString, typeof(IsamConnection).Namespace));
    }

    public IsamConnection OpenConnection()
    {
        var connection = new IsamConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Reads one value over a connection of its own.
    /// </summary>
    /// <remarks>
    /// Only usable once nothing else holds the source: these formats are files, and a back end such as dBASE
    /// keeps a table's file open for as long as the connection that touched it lives. Read back through the
    /// context while one is open - which is what a consumer does anyway.
    /// </remarks>
    public object? Scalar(string sql)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        var value = command.ExecuteScalar();
        return value == DBNull.Value ? null : value;
    }

    /// <summary>
    /// A table as the source lists it, without the decoration the format adds: a text table is listed by its
    /// file name (<c>Customers#csv</c>) and a worksheet with a trailing <c>$</c>.
    /// </summary>
    public static string BareName(string listed) =>
        System.IO.Path.GetFileNameWithoutExtension(listed.TrimEnd('$').Replace('#', '.'));

    /// <summary>
    /// Whether the source lists <paramref name="table" />. The comparison ignores case as well as decoration,
    /// because a format names its tables as its files are named: dBASE and FoxPro report <c>CUSTOMERS</c>.
    /// </summary>
    public static bool Lists(IEnumerable<string> tableNames, string table) =>
        tableNames.Any(n => string.Equals(BareName(n), table, StringComparison.OrdinalIgnoreCase));

    /// <summary>The name <paramref name="table" /> is listed under, to index the schema collections with.</summary>
    public static string Listed(IEnumerable<string> tableNames, string table) =>
        tableNames.Single(n => string.Equals(BareName(n), table, StringComparison.OrdinalIgnoreCase));

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, true);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
