#if NET40 || NET35
using System.IO;
#endif
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Npoi;

/// <summary>
///     Class ExcelHandler.
/// </summary>
public static class ExcelHandler
{
    /// <summary>
    ///     Gets the workbook.
    /// </summary>
    /// <param name="isXlsx">if set to <c>true</c> [is XLSX].</param>
    /// <returns>IWorkbook.</returns>
    public static IWorkbook CreateNewWorkbook(bool isXlsx = false)
    {
        IWorkbook? workbook;
        if (isXlsx)
        {
            workbook = new XSSFWorkbook();
        }
        else
        {
            workbook = new HSSFWorkbook();
        }

        return workbook;
    }

    /// <summary>
    ///     Determines whether the specified file name is XLSX.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    /// <returns><c>true</c> if the specified file name is XLSX; otherwise, <c>false</c>.</returns>
    public static bool IsXlsx(string fileName)
    {
        var isXlsx = false;
        if (!string.IsNullOrEmpty(fileName))
        {
            var extension = Path.GetExtension(fileName);
            isXlsx = extension.ToLower() == $".{ExcelReaderFormat.Xlsx.ToString().ToLower()}";
        }

        return isXlsx;
    }
}