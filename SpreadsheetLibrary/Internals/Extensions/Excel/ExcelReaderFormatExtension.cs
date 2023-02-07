using System;
using System.IO;
using System.Data;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Model.Excel;
using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals.Excel;

namespace SpreadsheetLibrary.Internals.Extensions.Excel;

/// <summary>
///     ExcelReaderFormatExtension class.
/// </summary>
internal static class ExcelReaderFormatExtension
{
    public static void ToDataSet(ExcelReaderFormat excelReaderFormat, ILogger? logger,
        IWorkbook workbook, DataSet dataSet, byte[] content)
    {
        for (var i = 0; i < workbook.NumberOfSheets; i++)
        {
            var dataTable = ToDataTable(excelReaderFormat, content, logger, i);
            if (dataTable != null)
            {
                dataSet.Tables.Add(dataTable);
            }
        }
    }

    /// <summary>
    ///     Converts to data set.
    /// </summary>
    /// <param name="excelReaderFormat">The excel reader format.</param>
    /// <param name="xlsStream">The XLS stream.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(ExcelReaderFormat excelReaderFormat, Stream xlsStream, ILogger? logger = null)
    {
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        if (xlsStream.Length > 0)
        {
            var memoryStream = new MemoryStream();
#if NET35
            Net35StreamExtension.CopyTo(xlsStream, memoryStream, 0x100000);
#else
            xlsStream.CopyTo(memoryStream);
#endif
            memoryStream.Seek(0, SeekOrigin.Begin);
            IWorkbook workbook = new XSSFWorkbook(memoryStream);
            ToDataSet(excelReaderFormat, logger, workbook, dataSet, memoryStream.ToArray());
        }

        return dataSet;
    }

    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="excelReaderFormat">The excel reader format.</param>
    /// <param name="array">The array.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="worksheetIndex">Index of the worksheet.</param>
    /// <returns>System.Nullable&lt;DataTable&gt;.</returns>
    public static DataTable? ToDataTable(this ExcelReaderFormat excelReaderFormat, byte[] array, ILogger? logger,
        int worksheetIndex)
    {
        var options = new ExcelReaderOptions
        {
            Format = excelReaderFormat,
            SheetIndex = worksheetIndex,
            SheetName = null,
            HeaderRowIndex = 0,
            RemoveEmptyRows = true,
            AllowDuplicateColumns = true,
            MaxColumns = null
        };
        try
        {
            return ((IExcelReader)new ExcelReaderInternal()).ToDataTable(array, options);
        }
        catch (Exception e)
        {
            logger?.LogError(e.Message);
            return null;
        }
    }
}