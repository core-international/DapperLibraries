using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals;

namespace SpreadsheetLibrary.Excel;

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
    public static IExcelReader Instance { get; } = new ExcelReaderInternal();
}