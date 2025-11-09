using System;
using System.IO;
using SpreadsheetLibrary.Excel;

namespace SpreadsheetLibrary.Extensions;

extern alias bt;

internal static class FileInfoHelper
{
    public const string Csv = ".csv";

    public static void CopyTo(this FileInfo info, MemoryStream memoryStream)
    {
        var copyLocked = bt::System.LockedFiles.CopyLocked(info);
        var bytes = File.ReadAllBytes(copyLocked);
        File.Delete(copyLocked);
        bt::System.ByteArrayExtension.CopyTo(bytes,memoryStream);
    }

    public static bool IsCsvFile(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName)?.ToLower() == Csv;
    }

    public static bool IsExcelFile(this FileInfo filesToProcess)
    {
        return filesToProcess.IsXlsx() ||
               filesToProcess.IsXlsm() ||
               filesToProcess.IsXls();
    }

    public static bool IsXls(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName)?.ToLower() == $".{nameof(ExcelReaderFormat.Xls).ToLower()}";
    }

    public static bool IsXlsm(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName)?.ToLower() ==
               $".{nameof(ExcelReaderFormat.Xlsm).ToLower()}";
    }

    public static bool IsXlsx(this FileInfo filesToProcess)
    {
        return Path.GetExtension(filesToProcess.FullName)?.ToLower() ==
               $".{nameof(ExcelReaderFormat.Xlsx).ToLower()}";
    }
}