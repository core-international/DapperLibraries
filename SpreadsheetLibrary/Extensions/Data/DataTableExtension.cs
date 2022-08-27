using System.Data;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Extensions.Npoi;

namespace SpreadsheetLibrary.Extensions.Data;

/// <summary>
///     DataTableExtension class.
/// </summary>
public static class DataTableExtension
{
    /// <summary>
    ///     Saves the worksheet to file.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="sheetName">Name of the sheet.</param>
    /// <param name="logger">The logger.</param>
    public static void SaveWorksheetToFile(this DataTable dataTable, string fileName, string sheetName, ILogger logger)
    {
        NpoiExtensions.SaveWorksheetToFile(null, sheetName, dataTable, fileName, logger);
    }
}