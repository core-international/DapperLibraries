using System.IO;
using SpreadsheetLibrary.Internals.Extensions;
using SpreadsheetLibrary.Internals.Interfaces;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Internals.BaseTypes;

internal class ContentHelper : IContentHelper
{
    private readonly FileInfo _info;

    public ContentHelper(FileInfo info)
    {
        _info = info;
    }

    public long GetLength()
    {
        return _info.Length;
    }

    public void CopyTo(MemoryStream memoryStream)
    {
        _info.CopyTo(memoryStream);
    }

    public bool IsXlsm()
    {
        return _info.FullName.ToLower().EndsWith($".{ExcelReaderFormat.Xlsm.ToString().ToLower()}");
    }

    public bool IsXlsx()
    {
        return _info.FullName.ToLower().EndsWith($".{ExcelReaderFormat.Xlsx.ToString().ToLower()}");
    }
}