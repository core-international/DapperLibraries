using System.Data;
using System.IO;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Interfaces;

public interface IExcelReader
{
    DataTable ToDataTable(byte[] bytes, ExcelReaderOptions? options = null);

    DataTable ToDataTable(FileInfo path, ExcelReaderOptions? options = null);
}