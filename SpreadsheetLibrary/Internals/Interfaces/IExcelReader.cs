using System.Data;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Internals.Interfaces;

/// <summary>
/// IExcelReader interface.
/// </summary>
internal interface IExcelReader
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
    DataTable ToDataTable(string path, ExcelReaderOptions? options = null);
}