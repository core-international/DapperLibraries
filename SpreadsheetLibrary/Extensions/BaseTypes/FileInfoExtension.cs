#if NET40 || NET35
using System;
using System.IO;
using System.Threading.Tasks;
#endif
using System.Data;
using System.Globalization;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Extensions.Csv;
using SpreadsheetLibrary.Extensions.Data;
using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Extensions.BaseTypes;

/// <summary>
///     FileInfoExtension class.
/// </summary>
public static class FileInfoExtension
{
    /// <summary>
    ///     The CSV
    /// </summary>
    private const string Csv = ".csv";

    /// <summary>
    ///     Copies the file to a memory stream.
    /// </summary>
    /// <param name="info">The information.</param>
    /// <param name="memoryStream">The memory stream.</param>
    public static void CopyTo(this FileInfo info, MemoryStream memoryStream)
    {
        var copyLocked = info.CopyLocked();
        var bytes = File.ReadAllBytes(copyLocked);
        File.Delete(copyLocked);
        bytes.CopyTo(memoryStream);
    }

    /// <summary>
    ///     Determines whether the file is CSV file.
    /// </summary>
    /// <param name="filesToProcess">The files to process.</param>
    /// <returns><c>true</c> if [is CSV file] [the specified files to process]; otherwise, <c>false</c>.</returns>
    public static bool IsCsvFile(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() == Csv;
    }

    /// <summary>
    ///     Determines whether the file is excel file.
    /// </summary>
    /// <param name="filesToProcess">The files to process.</param>
    /// <returns><c>true</c> if [is excel file] [the specified files to process]; otherwise, <c>false</c>.</returns>
    public static bool IsExcelFile(this FileInfo filesToProcess)
    {
        return IsXlsx(filesToProcess) ||
               IsXlsm(filesToProcess) ||
               IsXls(filesToProcess);
    }

    /// <summary>
    ///     Determines whether the file is XLS.
    /// </summary>
    /// <param name="filesToProcess">The files to process.</param>
    /// <returns><c>true</c> if the specified files to process is XLS; otherwise, <c>false</c>.</returns>
    public static bool IsXls(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() == $".{ExcelReaderFormat.Xls.ToString().ToLower()}";
    }

    /// <summary>
    ///     Determines whether the file is XLSM.
    /// </summary>
    /// <param name="filesToProcess">The files to process.</param>
    /// <returns><c>true</c> if the specified files to process is XLSM; otherwise, <c>false</c>.</returns>
    public static bool IsXlsm(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() ==
               $".{ExcelReaderFormat.Xlsm.ToString().ToLower()}";
    }

    /// <summary>
    ///     Determines whether the file is XLSX.
    /// </summary>
    /// <param name="filesToProcess">The files to process.</param>
    /// <returns><c>true</c> if the specified files to process is XLSX; otherwise, <c>false</c>.</returns>
    public static bool IsXlsx(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() ==
               $".{ExcelReaderFormat.Xlsx.ToString().ToLower()}";
    }

    /// <summary>
    ///     Processes to data set.
    /// </summary>
    /// <param name="fileToProcess">The file to process.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="tableNameSetter">The table name setter.</param>
    /// <returns>DataSet.</returns>
    public static async Task<DataSet> ProcessToDataSetAsync(this FileInfo fileToProcess,
        ILogger logger, ITableNameSetter tableNameSetter)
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
                    dataSet = CultureInfo.InvariantCulture.ToDataSet(fileToProcess.FullName);
                    tableNameSetter.SetTableNames(true, dataSet);
                }
            });
            run.Start();
            await run;
        }
        catch (Exception e)
        {
            logger.LogError($"Error getting the file {e.Message}");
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
    public static DataSet ToDataSet(this FileInfo info, ILogger logger, bool isXlsx)
    {
        var contentHelper = new ContentHelper(info);
        return contentHelper.ToDataSet(logger, isXlsx);
    }
}