#if NET40 || NET35
using System;
using System.IO;
#endif
using System.Data;
using Microsoft.Extensions.Logging;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Excel;
using SpreadsheetLibrary.Extensions.BaseTypes;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Extensions.Excel;

/// <summary>
///     ExcelReaderFormatExtension class.
/// </summary>
public static class ExcelReaderFormatExtension
{
    public static void ToDataSet(ExcelReaderFormat excelReaderFormat, ILogger logger,
        IWorkbook workbook, DataSet dataSet, byte[] content)
    {
        for (var i = 0; i < workbook.NumberOfSheets; i++)
        {
            var dataTable = excelReaderFormat.ToDataTable(content, logger, i);
            if (dataTable != null)
            {
                dataSet.Tables.Add(dataTable);
            }
        }
    }

    /// <summary>
    ///     Loads the workbook.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="stream">The stream.</param>
    /// <returns></returns>
    /// <exception cref="System.NotSupportedException"></exception>
    internal static IWorkbook LoadWorkbook(this ExcelReaderFormat format, Stream stream)
    {
        switch (format)
        {
            case ExcelReaderFormat.Xlsx:
                return new XSSFWorkbook(stream);

            case ExcelReaderFormat.Xls:
                return new HSSFWorkbook(stream);

            case ExcelReaderFormat.Xlsm:
                return new XSSFWorkbook(stream);
        }

        throw new NotSupportedException();
    }

    /// <summary>
    ///     Converts to data set.
    /// </summary>
    /// <param name="excelReaderFormat">The excel reader format.</param>
    /// <param name="xlsStream">The XLS stream.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this ExcelReaderFormat excelReaderFormat, Stream xlsStream, ILogger logger)
    {
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        if (xlsStream.Length > 0)
        {
            var memoryStream = new MemoryStream();
            xlsStream.CopyTo(memoryStream);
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
    public static DataTable? ToDataTable(this ExcelReaderFormat excelReaderFormat, byte[] array, ILogger logger,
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
            return ExcelReader.Instance.ToDataTable(array, options);
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return null;
        }
    }
}