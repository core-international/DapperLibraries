using System.Data;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;
using SpreadsheetLibrary.Extensions.Npoi;

namespace SpreadsheetLibrary.Extensions.Data;

/// <summary>
///     DataSetExtensions class.
/// </summary>
public static class DataSetExtensions
{
    /// <summary>
    ///     Exports to excel.
    /// </summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="autosizeColumns">if set to <c>true</c> auto size columns.</param>
    /// <param name="colorColumnNames">if set to <c>true</c> color column names.</param>
    /// <returns>System.Nullable&lt;IWorkbook&gt;.</returns>
    public static IWorkbook? ExportToExcel(this DataSet dataset, bool autosizeColumns = true,
        bool colorColumnNames = true)
    {
        IWorkbook? workbook = null;
        foreach (DataTable table in dataset.Tables)
        {
            workbook = workbook.CreateNewWorkbook(table.TableName,
                table.Rows.Count, table.Columns.Count);
            workbook = workbook.FillWorkbookFromDataTable(table.TableName,
                table, autosizeColumns, colorColumnNames);
        }

        return workbook;
    }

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

    /// <summary>
    ///     Saves to excel.
    /// </summary>
    /// <param name="dataSet">The table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="logger">The logger.</param>
    public static void SaveToExcel(this DataSet dataSet, string fileName, ILogger logger)
    {
        var worksheet = dataSet.ExportToExcel();
        worksheet!.SaveWorkbookToFile(fileName, logger);
    }

    /// <summary>
    ///     Saves to excel.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="logger">The logger.</param>
    public static void SaveToExcel(this DataTable table, string fileName, ILogger logger)
    {
        table.SaveWorksheetToFile(fileName, table.TableName, logger);
    }
}