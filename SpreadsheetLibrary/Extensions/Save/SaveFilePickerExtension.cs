#if NET40 || NET35
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
#endif
using System.Data;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Extensions.Data;
using SpreadsheetLibrary.Interfaces;
using NPOI.SS.Formula.Functions;

namespace SpreadsheetLibrary.Extensions.Save;

/// <summary>
///     SaveFilePickerExtension class.
/// </summary>
public static class SaveFilePickerExtension
{
    /// <summary>
    ///     Saves the data tables to excel.
    /// </summary>
    /// <param name="saveFilePicker">The save file picker.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="dataTables">The data tables.</param>
    /// <param name="list">The list.</param>
    /// <returns>System.ValueTuple&lt;System.Boolean, System.String&gt;.</returns>
    public static async Task<
        (bool, string)
    > SaveDataTablesToExcelAsync(this ISaveFilePicker saveFilePicker, ILogger logger,
        List<DataTable> dataTables, List<string> list)
    {
        var saveFile = "";
        bool isOK=true;
        var any = dataTables.Any(t => t.Rows.Count > 0);
        foreach (var dataTable in dataTables)
        {
            try
            {
                if (any)
                {
                    while (string.IsNullOrEmpty(saveFile))
                    {
                        var fileName = $"{DateTime.Now.ToString("yyyyMMdd-hhmmss")}.xls";
                        (isOK,saveFile)
                            = await saveFilePicker.PickFile(fileName);
                    }
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, $"Error picking a save file name: {e.Message}");
                saveFile = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            }

            list.Add(dataTable.TableName);
        }

        return (any,
#if NET35
            string.IsNullOrEmpty(saveFile)
#else
            string.IsNullOrWhiteSpace(saveFile) 
#endif
            || !isOK ? string.Empty : saveFile);
    }

    /// <summary>
    ///     Saves the data tables to excel.
    /// </summary>
    /// <param name="saveFilePicker">The save file picker.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="saveOverlappings">if set to <c>true</c> save overlapping.</param>
    /// <param name="dataTables">The data tables.</param>
    /// <param name="list">The list.</param>
    public static async Task SaveDataTablesToExcelAsync(this ISaveFilePicker saveFilePicker, DataSet dataSet, ILogger logger,
        bool saveOverlappings, List<DataTable> dataTables, List<string> list)
    {
        if (dataTables.Count > 0 && dataTables.Any(t => t.Rows.Count > 0) && saveOverlappings)
        {
            var (any, saveFile) 
                = await saveFilePicker.SaveDataTablesToExcelAsync(logger, dataTables, list);

            try
            {
                if (any && !string.IsNullOrEmpty(saveFile))
                {
                    dataSet.ToExcelFile(saveFile, logger);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, $"Error saving the excel file: {e.Message}");
            }
        }
    }
}