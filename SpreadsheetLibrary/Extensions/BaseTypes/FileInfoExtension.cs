using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Extensions;
using SpreadsheetLibrary.Extensions.Csv;

namespace SpreadsheetLibrary.BaseTypes;

public static class FileInfoExtension
{
    extension(FileInfo info)
    {
        public DataSet? ToDataSet(ILogger? logger = null)
        {
            return ToDataSet(info, CultureInfo.CurrentCulture, logger);
        }

        public DataSet? ToDataSet(CultureInfo cultureInfo, ILogger? logger = null)
        {
            var task = new Func<Task<DataSet?>>(() => ToDataSetAsync(info, cultureInfo, logger)).Run();
            WaiterContainer.Instance.Waiter.WaitForTask(task);
            return task.Result;
        }

        public DataSet? ToDataSet(ITableNameSetter tableNameSetter,
            ILogger? logger = null)
        {
            var task = new Func<Task<DataSet?>>(() =>
                ToDataSetAsync(info, CultureInfo.InvariantCulture, tableNameSetter, logger)).Run();
            WaiterContainer.Instance.Waiter.WaitForTask(task);
            return task.Result;
        }
    }

    public static DataSet? ToDataSet(FileInfo fileToProcess, CultureInfo cultureInfo,
        ITableNameSetter tableNameSetter, ILogger? logger = null)
    {
        var task = new Func<Task<DataSet?>>(() =>
            ToDataSetAsync(fileToProcess, cultureInfo, tableNameSetter, logger)).Run();
        WaiterContainer.Instance.Waiter.WaitForTask(task);
        return task.Result;
    }

    extension(FileInfo info)
    {
        public Task<DataSet?> ToDataSetAsync(ILogger? logger = null)
        {
            return ToDataSetAsync(info, CultureInfo.CurrentCulture, logger);
        }

        public async Task<DataSet?> ToDataSetAsync(CultureInfo cultureInfo,
            ILogger? logger = null)
        {
            if (info.IsExcelFile())
            {
                var contentHelper = new ContentHelper(info);
                return await contentHelper.ToDataSetAsync(logger, info.IsXlsx());
            }

            var dataSet = new DataSet();
            var dataTable = await cultureInfo.ToDataTableAsync(info);
            dataSet.Tables.Add(dataTable);
            return dataSet;
        }

        public async Task<DataSet?> ToDataSetAsync(ITableNameSetter tableNameSetter,
            ILogger? logger = null)
        {
            return await ToDataSetAsync(info, CultureInfo.InvariantCulture, tableNameSetter, logger);
        }
    }

    public static async Task<DataSet?> ToDataSetAsync(FileInfo fileToProcess, CultureInfo cultureInfo,
        ITableNameSetter tableNameSetter, ILogger? logger = null)
    {
        var dataSet = new DataSet();
        try
        {
            var run = new Task(() =>
            {
                if (fileToProcess.IsExcelFile())
                {
                    dataSet = fileToProcess.ToDataSet(logger);
                    tableNameSetter.SetTableNames(false, dataSet);
                }

                else if (fileToProcess.IsCsvFile())
                {
                    dataSet = cultureInfo.ToDataSet(fileToProcess);
                    tableNameSetter.SetTableNames(true, dataSet);
                }
            });
            run.Start();
            await run;
        }
        catch (Exception e)
        {
            logger?.LogError($"Error getting the file {e.Message}");
        }

        return dataSet;
    }

    public static DataTable? ToDataTable(this FileInfo info, ILogger? logger = null)
    {
        return ToDataTable(info, CultureInfo.CurrentCulture, logger);
    }

    public static DataTable? ToDataTable(this FileInfo info, CultureInfo cultureInfo, ILogger? logger = null)
    {
        var dataSetAsync = ToDataSetAsync(info, cultureInfo, logger);
        WaiterContainer.Instance.Waiter.WaitForTask(dataSetAsync);
        return dataSetAsync.Result?.Tables.Cast<DataTable>().FirstOrDefault();
    }

    public static Task<DataTable?> ToDataTableAsync(this FileInfo info, ILogger? logger = null)
    {
        return ToDataTableAsync(info, CultureInfo.CurrentCulture, logger);
    }

    public static async Task<DataTable?> ToDataTableAsync(this FileInfo info, CultureInfo cultureInfo,
        ILogger? logger = null)
    {
        return (await new Func<Task<DataSet?>>(() => ToDataSetAsync(info, cultureInfo, logger)).Run())?.Tables
            .Cast<DataTable>().FirstOrDefault();
    }
}