using System.IO;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Model.Excel;
using SpreadsheetLibrary.Internals.Interfaces;
using SpreadsheetLibrary.Internals.Extensions.Excel;
using System;

namespace SpreadsheetLibrary.Internals.Extensions;

/// <summary>
///     ContentHelperExtension class.
/// </summary>
internal static class ContentHelperExtension
{
    /// <summary>
    ///     Converts to data set.
    /// </summary>
    /// <param name="contentHelper">The content helper.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="isXlsx">if set to <c>true</c> is XLSX.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this IContentHelper contentHelper, ILogger? logger, bool isXlsx)
    {
        return new Func<Task<DataSet>>(() => ToDataSetAsync(contentHelper, logger, isXlsx)).Run().Result;
    }

    /// <summary>
    ///     Converts to data set.
    /// </summary>
    /// <param name="contentHelper">The content helper.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="isXlsx">if set to <c>true</c> is XLSX.</param>
    /// <returns>DataSet.</returns>
    public static Task<DataSet> ToDataSetAsync(this IContentHelper contentHelper, ILogger? logger, bool isXlsx)
    {
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        IWorkbook workbook;
        if (contentHelper.GetLength() > 0)
        {
            var memoryStream = new MemoryStream();
            contentHelper.CopyTo(memoryStream);
            memoryStream.Seek(0, SeekOrigin.Begin);
            logger?.LogInformation("Loading excel in memory");
            if (isXlsx)
            {
                workbook = new XSSFWorkbook(memoryStream);
            }
            else
            {
                workbook = new HSSFWorkbook(memoryStream);
            }

            var array = memoryStream.ToArray();
            for (var i = 0; i < workbook.NumberOfSheets; i++)
            {
                var excelReaderFormat =
                    contentHelper.IsXlsx()
                        ? ExcelReaderFormat.Xlsx
                        : contentHelper.IsXlsm()
                            ? ExcelReaderFormat.Xlsm
                            : ExcelReaderFormat.Xls;
                logger?.LogInformation($"Converting worksheet '{workbook.GetSheetName(i)}' to data table");
                var dataTable = ExcelReaderFormatExtension.ToDataTable(excelReaderFormat, array, logger, i);
                if (dataTable != null)
                {
                    dataTable.TableName = workbook.GetSheetName(i);
                    logger?.LogInformation($"Adding table '{dataTable.TableName}' to data set.");
                    dataSet.Tables.Add(dataTable);
                }
            }
        }

        return dataSet.FromResult();
    }
}