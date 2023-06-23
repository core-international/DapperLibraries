using System;
using System.IO;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Internals.Extensions;

internal static class FileInfoHelper
{
    public const string Csv = ".csv";

    public static void CopyTo(this FileInfo info, MemoryStream memoryStream)
    {
        var copyLocked = info.CopyLocked();
        var bytes = File.ReadAllBytes(copyLocked);
        File.Delete(copyLocked);
        bytes.CopyTo(memoryStream);
    }

    public static bool IsCsvFile(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() == FileInfoHelper.Csv;
    }

    public static bool IsExcelFile(this FileInfo filesToProcess)
    {
        return filesToProcess.IsXlsx() ||
               filesToProcess.IsXlsm() ||
               filesToProcess.IsXls();
    }

    public static bool IsXls(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() == $".{ExcelReaderFormat.Xls.ToString().ToLower()}";
    }

    public static bool IsXlsm(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() ==
               $".{ExcelReaderFormat.Xlsm.ToString().ToLower()}";
    }

    public static bool IsXlsx(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName).ToLower() ==
               $".{ExcelReaderFormat.Xlsx.ToString().ToLower()}";
    }
}