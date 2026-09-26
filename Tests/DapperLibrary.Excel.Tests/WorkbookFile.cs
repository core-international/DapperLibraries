using DapperLibrary.Configuration;
using DapperLibrary.Excel.DbContexts;
using Isam.Data.IsamClient;

namespace DapperLibrary.Excel.Tests;

/// <summary>
/// A private, throwaway workbook in a temp directory. The ISAM name in <c>Extended Properties</c> is what picks
/// the file format, so the same fixture serves .xlsx and .xls.
/// </summary>
internal sealed class WorkbookFile : IDisposable
{
    public const string ConnectionStringName = "ExcelConnectionString";

    /// <summary>The two workbook formats, as a consumer writes them.</summary>
    public const string Xlsx = "Excel 12.0 Xml";
    public const string Xls = "Excel 8.0";

    public string Path { get; } =
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dapper-excel-tests", Guid.NewGuid().ToString("N"));

    public string File { get; }

    public string ConnectionString { get; }

    /// <param name="isam">The ISAM name, <see cref="Xlsx" /> or <see cref="Xls" />.</param>
    /// <param name="directorySource">
    /// True to point Data Source at the directory rather than the workbook, the other shape the provider accepts.
    /// </param>
    public WorkbookFile(string isam = Xlsx, bool directorySource = false)
    {
        Directory.CreateDirectory(Path);
        File = System.IO.Path.Combine(Path, isam == Xls ? "book.xls" : "book.xlsx");
        ConnectionString = "Data Source=" + (directorySource ? Path : File)
                                          + ";Extended Properties=\"" + isam + ";HDR=YES\"";
    }

    public ExcelDapperContext CreateContext()
    {
        return new ExcelDapperContext(new DapperConnectionStringSettings(ConnectionStringName,
            ConnectionString, typeof(IsamConnection).Namespace));
    }

    public IsamConnection OpenConnection()
    {
        var connection = new IsamConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public object? Scalar(string sql)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        var value = command.ExecuteScalar();
        return value == DBNull.Value ? null : value;
    }

    /// <summary>A worksheet as the source lists it, without its trailing <c>$</c>.</summary>
    public static string BareName(string listed) => listed.TrimEnd('$');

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
