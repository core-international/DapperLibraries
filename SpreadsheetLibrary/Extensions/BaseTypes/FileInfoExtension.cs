using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals.BaseTypes;
using SpreadsheetLibrary.Internals.Extensions;
using SpreadsheetLibrary.Internals.Extensions.Csv;

namespace SpreadsheetLibrary.Extensions.BaseTypes;

public static class FileInfoExtension
{
    public static DataSet ToDataSet(this FileInfo info, ILogger? logger = null)
    {
        return ToDataSet(info, CultureInfo.CurrentCulture, logger);
    }

    public static DataSet ToDataSet(this FileInfo info, CultureInfo cultureInfo, ILogger? logger = null)
    {
        return new Func<Task<DataSet>>(() => ToDataSetAsync(info, cultureInfo, logger)).Run().WaitForTask();
    }

    public static DataSet ToDataSet(this FileInfo fileToProcess,
        ITableNameSetter tableNameSetter,
        ILogger? logger = null)
    {
        return new Func<Task<DataSet>>(() =>
            ToDataSetAsync(fileToProcess, CultureInfo.InvariantCulture, tableNameSetter, logger)).Run().WaitForTask();
    }

    public static DataSet ToDataSet(FileInfo fileToProcess, CultureInfo cultureInfo,
        ITableNameSetter tableNameSetter, ILogger? logger = null)
    {
        return new Func<Task<DataSet>>(() =>
            ToDataSetAsync(fileToProcess, cultureInfo, tableNameSetter, logger)).Run().WaitForTask();
    }

    public static Task<DataSet> ToDataSetAsync(this FileInfo info, ILogger? logger = null)
    {
        return ToDataSetAsync(info, CultureInfo.CurrentCulture, logger);
    }

    public static async Task<DataSet> ToDataSetAsync(this FileInfo info, CultureInfo cultureInfo,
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

    public static async Task<DataSet> ToDataSetAsync(this FileInfo fileToProcess,
        ITableNameSetter tableNameSetter,
        ILogger? logger = null)
    {
        return await ToDataSetAsync(fileToProcess, CultureInfo.InvariantCulture, tableNameSetter, logger);
    }

    public static async Task<DataSet> ToDataSetAsync(FileInfo fileToProcess, CultureInfo cultureInfo,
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
        return ToDataSetAsync(info, cultureInfo, logger).WaitForTask().Tables.Cast<DataTable>().FirstOrDefault();
    }

    public static Task<DataTable?> ToDataTableAsync(this FileInfo info, ILogger? logger = null)
    {
        return ToDataTableAsync(info, CultureInfo.CurrentCulture, logger);
    }

    public static async Task<DataTable?> ToDataTableAsync(this FileInfo info, CultureInfo cultureInfo,
        ILogger? logger = null)
    {
        return (await new Func<Task<DataSet>>(() => ToDataSetAsync(info, cultureInfo, logger)).Run()).Tables
            .Cast<DataTable>().FirstOrDefault();
    }
}