using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals;
using SpreadsheetLibrary.Internals.Excel;

namespace SpreadsheetLibrary.Excel;

/// <summary>
///     Class ExcelReaderInternal.
/// </summary>
public static class ExcelReader
{
    public static IExcelReader GetExcelReader()
    {
        return new ExcelReaderInternal();
    }
}