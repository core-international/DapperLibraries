using System.Data;
using NPOI.SS.UserModel;
using SpreadsheetLibrary.Internals.Extensions.Npoi;

namespace SpreadsheetLibrary.Internals.Extensions;

internal static class WorkbookExtensions
{
    /// <summary>
    ///     Gets the workbook from data table.
    /// </summary>
    /// <param name="sourceWorkbook">The source workbook.</param>
    /// <param name="sheetName">Name of the sheet.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>IWorkbook.</returns>
    public static IWorkbook GetWorkbookFromDataTable(this IWorkbook sourceWorkbook, string sheetName,
        DataTable dataTable)
    {
        var workbook = sourceWorkbook.CreateNewWorkbook(sheetName, 0, dataTable.Columns.Count);
        return workbook;
    }
}