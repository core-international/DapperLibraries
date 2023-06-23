using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Extensions.Data;
using SpreadsheetLibrary.Interfaces;

namespace SpreadsheetLibrary.Extensions.Save;

public static class SaveFilePickerExtension
{
    public static async Task<(bool, string)> SaveDataTablesToExcelAsync(this ISaveFilePicker saveFilePicker, ILogger? logger,
        List<DataTable> dataTables, List<string> list)
    {
        var saveFile = "";
        bool isOK = true;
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
                        (isOK, saveFile)
                            = await saveFilePicker.PickFile(fileName);
                    }
                }
            }
            catch (Exception e)
            {
                logger?.LogError(e, $"Error picking a save file name: {e.Message}");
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

    public static async Task SaveDataTablesToExcelAsync(this ISaveFilePicker saveFilePicker, DataSet dataSet, ILogger? logger,
        bool saveOverlappings, List<DataTable> dataTables, List<string> list, bool isXlsx = false)
    {
        if (dataTables.Count > 0 && dataTables.Any(t => t.Rows.Count > 0) && saveOverlappings)
        {
            var (any, saveFile)
                = await saveFilePicker.SaveDataTablesToExcelAsync(logger, dataTables, list);

            try
            {
                if (any && !string.IsNullOrEmpty(saveFile))
                {
                    dataSet.ToExcel(saveFile, isXlsx, logger);
                }
            }
            catch (Exception e)
            {
                logger?.LogError(e, $"Error saving the excel file: {e.Message}");
            }
        }
    }
}