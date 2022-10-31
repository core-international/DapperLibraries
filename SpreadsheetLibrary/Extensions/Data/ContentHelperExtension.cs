#if NET40 || NET35
using System.IO;
#endif
using System.Data;
using Microsoft.Extensions.Logging;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Extensions.Excel;
using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Extensions.Data;

/// <summary>
///     ContentHelperExtension class.
/// </summary>
public static class ContentHelperExtension
{
    /// <summary>
    ///     Converts to data set.
    /// </summary>
    /// <param name="contentHelper">The content helper.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="isXlsx">if set to <c>true</c> is XLSX.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this IContentHelper contentHelper, ILogger logger, bool isXlsx)
    {
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        IWorkbook workbook;
        if (contentHelper.GetLength() > 0)
        {
            var memoryStream = new MemoryStream();
            contentHelper.CopyTo(memoryStream);
            memoryStream.Seek(0, SeekOrigin.Begin);
            logger.LogInformation("Loading excel in memory");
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
                logger.LogInformation($"Converting worksheet '{workbook.GetSheetName(i)}' to data table");
                var dataTable = excelReaderFormat.ToDataTable(array, logger, i);
                if (dataTable != null)
                {
                    dataTable.TableName = workbook.GetSheetName(i);
                    logger.LogInformation($"Adding table '{dataTable.TableName}' to data set.");
                    dataSet.Tables.Add(dataTable);
                }
            }
        }

        return dataSet;
    }
}