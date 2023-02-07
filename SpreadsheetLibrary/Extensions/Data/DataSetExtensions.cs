using System;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Internals.Npoi;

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
    ///     Saves to excel.
    /// </summary>
    /// <param name="dataSet">The table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="isXlsx"></param>
    /// <param name="logger">The logger.</param>
    public static void ToExcel(this DataSet dataSet, string fileName, bool isXlsx=false, ILogger? logger = null)
    {
        var worksheet = dataSet.ToExcel(isXlsx);
        NpoiHelper.SaveWorkbookToFile(worksheet!, fileName, logger);
    }

    /// <summary>
    ///     Saves to excel.
    /// </summary>
    /// <param name="dataSet">The table.</param>
    /// <param name="isXlsx"></param>
    /// <param name="logger">The logger.</param>
    public static byte[]? ToExcelBypeArray(this DataSet dataSet, bool isXlsx=false, ILogger? logger = null)
    {
        var worksheet = dataSet.ToExcel(isXlsx);
        return NpoiHelper.SaveWorkbookToFile(worksheet!, logger);
    }

    /// <summary>
    ///     Saves to excel.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="isXlsx"></param>
    /// <param name="logger">The logger.</param>
    public static void ToExcel(this DataTable table, string fileName, bool isXlsx=false, ILogger? logger = null)
    {
        table.ToExcel(fileName, table.TableName, isXlsx, logger);
    }
}