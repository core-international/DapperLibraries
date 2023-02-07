using System.Data;
using System.IO;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Interfaces;

/// <summary>
/// IExcelReader interface.
/// </summary>
public interface IExcelReader
{
    /// <summary>
    ///     Returns data table object from the excel file with values retrieved as strings.
    /// </summary>
    /// <param name="bytes">Excel file bytes.</param>
    /// <param name="options">Settings you might want to change.</param>
    /// <returns>DataTable.</returns>
    /// <exception cref="System.ArgumentNullException">bytes</exception>
    DataTable ToDataTable(byte[] bytes, ExcelReaderOptions? options = null);

    /// <summary>
    ///     Returns data table object from the excel file with values retrieved as strings.
    /// </summary>
    /// <param name="path">Relative or absolute path to the excel file.</param>
    /// <param name="options">Settings you might want to change.</param>
    /// <returns>DataTable.</returns>
    /// <exception cref="System.ArgumentNullException">path</exception>
    DataTable ToDataTable(FileInfo path, ExcelReaderOptions? options = null);
}