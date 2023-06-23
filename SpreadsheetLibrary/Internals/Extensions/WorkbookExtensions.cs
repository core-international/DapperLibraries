using System.Data;
using NPOI.SS.UserModel;
using SpreadsheetLibrary.Internals.Npoi;

namespace SpreadsheetLibrary.Internals.Extensions;

internal static class WorkbookExtensions
{
    public static IWorkbook GetWorkbookFromDataTable(this IWorkbook sourceWorkbook, string sheetName,
        DataTable dataTable)
    {
        return NpoiHelper.CreateNewWorkbook(sourceWorkbook, sheetName, 0, dataTable.Columns.Count);
    }
}