using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals.BaseTypes;
using SpreadsheetLibrary.Internals.Extensions;
using SpreadsheetLibrary.Internals.Extensions.Csv;

namespace SpreadsheetLibrary.Extensions.BaseTypes;

/// <summary>
///     FileInfoExtension class.
/// </summary>
public static class FileInfoExtension
{
    /// <summary>
    ///     Converts the file to data set.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this FileInfo info, ILogger? logger = null)
    {
        return ToDataSet(info, CultureInfo.CurrentCulture, logger);
    }

    /// <summary>
    ///     Converts to dataset.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static DataSet ToDataSet(this FileInfo info, CultureInfo cultureInfo, ILogger? logger = null)
    {
        return new Func<Task<DataSet>>(() => ToDataSetAsync(info, cultureInfo, logger)).Run().Result;
    }

    /// <summary>
    ///     Processes to data set.
    /// </summary>
    /// <param name="fileToProcess">The file to process.</param>
    /// <param name="tableNameSetter">The table name setter.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this FileInfo fileToProcess,
        ITableNameSetter tableNameSetter,
        ILogger? logger = null)
    {
        return new Func<Task<DataSet>>(() =>
            ToDataSetAsync(fileToProcess, CultureInfo.InvariantCulture, tableNameSetter, logger)).Run().Result;
    }

    /// <summary>
    ///     Converts to data set.
    /// </summary>
    /// <param name="fileToProcess">The file to process.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="tableNameSetter">The table name setter.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static DataSet ToDataSet(FileInfo fileToProcess, CultureInfo cultureInfo,
        ITableNameSetter tableNameSetter, ILogger? logger = null)
    {
        return new Func<Task<DataSet>>(() =>
            ToDataSetAsync(fileToProcess, cultureInfo, tableNameSetter, logger)).Run().Result;
    }

    /// <summary>
    ///     Converts the file to data set.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DataSet.</returns>
    public static Task<DataSet> ToDataSetAsync(this FileInfo info, ILogger? logger = null)
    {
        return ToDataSetAsync(info, CultureInfo.CurrentCulture, logger);
    }

    /// <summary>
    ///     Converts to dataset.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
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

    /// <summary>
    ///     Processes to data set.
    /// </summary>
    /// <param name="fileToProcess">The file to process.</param>
    /// <param name="tableNameSetter">The table name setter.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DataSet.</returns>
    public static async Task<DataSet> ToDataSetAsync(this FileInfo fileToProcess,
        ITableNameSetter tableNameSetter,
        ILogger? logger = null)
    {
        return await ToDataSetAsync(fileToProcess, CultureInfo.InvariantCulture, tableNameSetter, logger);
    }

    /// <summary>
    ///     Converts to data set.
    /// </summary>
    /// <param name="fileToProcess">The file to process.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="tableNameSetter">The table name setter.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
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

    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static DataTable? ToDataTable(this FileInfo info, ILogger? logger = null)
    {
        return ToDataTable(info, CultureInfo.CurrentCulture, logger);
    }

    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static DataTable? ToDataTable(this FileInfo info, CultureInfo cultureInfo, ILogger? logger = null)
    {
        return ToDataSetAsync(info, cultureInfo, logger).Result.Tables.Cast<DataTable>().FirstOrDefault();
    }

    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static Task<DataTable?> ToDataTableAsync(this FileInfo info, ILogger? logger = null)
    {
        return ToDataTableAsync(info, CultureInfo.CurrentCulture, logger);
    }

    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static async Task<DataTable?> ToDataTableAsync(this FileInfo info, CultureInfo cultureInfo,
        ILogger? logger = null)
    {
        return (await new Func<Task<DataSet>>(() => ToDataSetAsync(info, cultureInfo, logger)).Run()).Tables
            .Cast<DataTable>().FirstOrDefault();
    }
}