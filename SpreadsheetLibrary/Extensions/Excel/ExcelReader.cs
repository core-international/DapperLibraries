using System.Data;
using Microsoft.Extensions.Options;
using SpreadsheetLibrary.Internals;
using SpreadsheetLibrary.Internals.Interfaces;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Extensions.Excel;

/// <summary>
///     Class ExcelReaderInternal.
/// </summary>
public static class ExcelReader
{
    /// <summary>
    /// Gets the instance.
    /// </summary>
    /// <value>
    /// The instance.
    /// </value>
    private static IExcelReader Instance { get; } = new ExcelReaderInternal();

    /// <summary>
    /// Converts to data table.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="array">The array.</param>
    /// <returns></returns>
    public static DataTable? ToDataTable(this ExcelReaderOptions? options, byte[] array)
    {
        return Instance.ToDataTable(array, options);
    }

    public static DataTable ToDataTable(this ExcelReaderOptions? options, string path)
    {
        return Instance.ToDataTable(path, options);
    }
}