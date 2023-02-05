using System;
using System.IO;
using System.Threading.Tasks;
using System.Data;
using System.Globalization;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals;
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
    ///     Processes to data set.
    /// </summary>
    /// <param name="fileToProcess">The file to process.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="tableNameSetter">The table name setter.</param>
    /// <returns>DataSet.</returns>
    public static async Task<DataSet> ToDataSetAsync(this FileInfo fileToProcess,
        ILogger? logger, ITableNameSetter tableNameSetter)
    {
        var dataSet = new DataSet();
        try
        {
            var run = new Task(() =>
            {
                if (fileToProcess.IsExcelFile())
                {
                    dataSet = fileToProcess.ToDataSet(logger, fileToProcess.IsXlsx());
                    tableNameSetter.SetTableNames(false, dataSet);
                }

                else if (fileToProcess.IsCsvFile())
                {
                    dataSet = CultureInfo.InvariantCulture.ToDataSet(fileToProcess);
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
    ///     Converts the file to data set.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="isXlsx">if set to <c>true</c> [is XLSX].</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this FileInfo info, ILogger? logger, bool isXlsx)
    {
        var contentHelper = new ContentHelper(info);
        return contentHelper.ToDataSet(logger, isXlsx);
    }
}