using System;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Internals.Npoi;

namespace SpreadsheetLibrary.Extensions.Data;

public static class DataSetExtensions
{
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

    public static void ToExcel(this DataSet dataSet, string fileName, bool isXlsx=false, ILogger? logger = null)
    {
        var worksheet = dataSet.ToExcel(isXlsx);
        NpoiHelper.SaveWorkbookToFile(worksheet!, fileName, logger);
    }

    public static byte[]? ToExcelBypeArray(this DataSet dataSet, bool isXlsx=false, ILogger? logger = null)
    {
        var worksheet = dataSet.ToExcel(isXlsx);
        return NpoiHelper.SaveWorkbookToFile(worksheet!, logger);
    }

    public static void ToExcel(this DataTable table, string fileName, bool isXlsx=false, ILogger? logger = null)
    {
        table.ToExcel(fileName, table.TableName, isXlsx, logger);
    }
}