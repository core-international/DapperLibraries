using SpreadsheetLibrary.Internals.Excel;
using System.Data;
using System.IO;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Extensions.Excel;

/// <summary>
///     Class ExcelReaderInternal.
/// </summary>
public static class ExcelReader
{
    public static DataTable ToDataTable(this FileInfo path, ExcelReaderOptions? options)
    {
        return new ExcelReaderInternal().ToDataTable(path, options);
    }

    public static DataTable ToDataTable(this byte[] bytes, ExcelReaderOptions? options)
    {
        return new ExcelReaderInternal().ToDataTable(bytes, options);
    }
}