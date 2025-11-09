using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using Microsoft.Extensions.Logging;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Excel;
using SpreadsheetLibrary.Extensions.Excel;
using SpreadsheetLibrary.Interfaces;

namespace SpreadsheetLibrary.Extensions;

internal static class ContentHelperExtension
{
    extension(IContentHelper contentHelper)
    {
        public DataSet? ToDataSet(ILogger? logger, bool isXlsx)
        {
            var task = new Func<Task<DataSet>>(() => ToDataSetAsync(contentHelper, logger, isXlsx)).Run();
            WaiterContainer.Instance.Waiter.WaitForTask(task);
            return task.Result;
        }

        public Task<DataSet> ToDataSetAsync(ILogger? logger, bool isXlsx)
        {
            var dataSet = new DataSet();
            dataSet.Tables.Clear();
            if (contentHelper.GetLength() > 0)
            {
                var memoryStream = new MemoryStream();
                contentHelper.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                logger?.LogInformation("Loading excel in memory");
                IWorkbook workbook;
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
                    var dataTable = excelReaderFormat.ToDataTable(array, logger, i);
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
}