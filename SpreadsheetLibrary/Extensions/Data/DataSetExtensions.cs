using System;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;
using SpreadsheetLibrary.Internals.Extensions.Npoi;

namespace SpreadsheetLibrary.Extensions.Data;

/// <summary>
///     DataSetExtensions class.
/// </summary>
public static class DataSetExtensions
{
    /// <summary>
    ///     Converts to csv.
    /// </summary>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="filePath">The file path.</param>
    /// <param name="logger">The logger.</param>
    public static void ToCsv(this CultureInfo cultureInfo, DataTable dataTable, string filePath, ILogger? logger = null)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            File.WriteAllText(filePath, dataTable.ToCsv(cultureInfo));
        }
        catch (Exception e)
        {
            logger?.LogError(e, e.Message);
        }
    }

    /// <summary>
    ///     Exports to excel.
    /// </summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="autosizeColumns">if set to <c>true</c> auto size columns.</param>
    /// <param name="colorColumnNames">if set to <c>true</c> color column names.</param>
    /// <returns>System.Nullable&lt;IWorkbook&gt;.</returns>
    public static IWorkbook? ToExcel(this DataSet dataset, bool autosizeColumns = true,
        bool colorColumnNames = true)
    {
        IWorkbook? workbook = null;
        foreach (DataTable table in dataset.Tables)
        {
            if (table.TableName.Length > 30)
            {
                table.TableName =
                    $"{table.TableName.Substring(0, 3)}..{table.TableName.Substring(table.TableName.Length - 25)}";
            }
            workbook = workbook.CreateNewWorkbook(table.TableName,
                table.Rows.Count, table.Columns.Count);
            workbook = workbook.FillWorkbookFromDataTable(table.TableName,
                table, autosizeColumns, colorColumnNames);
        }

        return workbook;
    }

    /// <summary>
    ///     Saves to excel.
    /// </summary>
    /// <param name="dataSet">The table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="logger">The logger.</param>
    public static void ToExcelFile(this DataSet dataSet, string fileName, ILogger? logger = null)
    {
        var worksheet = dataSet.ToExcel();
        worksheet!.SaveWorkbookToFile(fileName, logger);
    }

    /// <summary>
    ///     Saves to excel.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="logger">The logger.</param>
    public static void ToExcelFile(this DataTable table, string fileName, ILogger? logger = null)
    {
        table.ToWorksheetToFile(fileName, table.TableName, logger);
    }
}