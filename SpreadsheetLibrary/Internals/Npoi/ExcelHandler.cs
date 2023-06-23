using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Internals.Npoi;

internal static class ExcelHandler
{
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