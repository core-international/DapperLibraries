using System.Data;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Extensions.Data;
using SpreadsheetLibrary.Interfaces;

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
    public static async Task<(bool, string)> SaveDataTablesToExcel(this ISaveFilePicker saveFilePicker, ILogger logger,
        List<DataTable> dataTables, List<string> list)
    {
        var saveFile = "";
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
                        saveFile = await saveFilePicker.PickFile(fileName);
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

        return (any, saveFile);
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
    public static async Task SaveDataTablesToExcel(this ISaveFilePicker saveFilePicker, DataSet dataSet, ILogger logger,
        bool saveOverlappings, List<DataTable> dataTables, List<string> list)
    {
        if (dataTables.Count > 0 && dataTables.Any(t => t.Rows.Count > 0) && saveOverlappings)
        {
            var (any, saveFile) = await saveFilePicker.SaveDataTablesToExcel(logger, dataTables, list);

            try
            {
                if (any)
                {
                    dataSet.SaveToExcel(saveFile, logger);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, $"Error saving the excel file: {e.Message}");
            }
        }
    }
}