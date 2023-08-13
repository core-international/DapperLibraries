using System.Data;
using System.IO;
using SpreadsheetLibrary.Excel;

namespace SpreadsheetLibrary;

public interface IExcelReader
{
    DataTable ToDataTable(byte[] bytes, ExcelReaderOptions? options = null);

    DataTable ToDataTable(FileInfo path, ExcelReaderOptions? options = null);
}