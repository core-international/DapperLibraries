using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Internals.Extensions
{
    internal static class FileInfoHelper
    {
        /// <summary>
        ///     The CSV
        /// </summary>
        public const string Csv = ".csv";

        /// <summary>
        ///     Copies the file to a memory stream.
        /// </summary>
        /// <param name="info">The information.</param>
        /// <param name="memoryStream">The memory stream.</param>
        public static void CopyTo(this FileInfo info, MemoryStream memoryStream)
        {
            var copyLocked = info.CopyLocked();
            var bytes = File.ReadAllBytes(copyLocked);
            File.Delete(copyLocked);
            bytes.CopyTo(memoryStream);
        }

        /// <summary>
        ///     Determines whether the file is CSV file.
        /// </summary>
        /// <param name="filesToProcess">The files to process.</param>
        /// <returns><c>true</c> if [is CSV file] [the specified files to process]; otherwise, <c>false</c>.</returns>
        public static bool IsCsvFile(this FileInfo filesToProcess)
        {
            return Path.GetExtension(filesToProcess.FullName).ToLower() == FileInfoHelper.Csv;
        }

        /// <summary>
        ///     Determines whether the file is excel file.
        /// </summary>
        /// <param name="filesToProcess">The files to process.</param>
        /// <returns><c>true</c> if [is excel file] [the specified files to process]; otherwise, <c>false</c>.</returns>
        public static bool IsExcelFile(this FileInfo filesToProcess)
        {
            return filesToProcess.IsXlsx() ||
                   filesToProcess.IsXlsm() ||
                   filesToProcess.IsXls();
        }

        /// <summary>
        ///     Determines whether the file is XLS.
        /// </summary>
        /// <param name="filesToProcess">The files to process.</param>
        /// <returns><c>true</c> if the specified files to process is XLS; otherwise, <c>false</c>.</returns>
        public static bool IsXls(this FileInfo filesToProcess)
        {
            return Path.GetExtension(filesToProcess.FullName).ToLower() == $".{ExcelReaderFormat.Xls.ToString().ToLower()}";
        }

        /// <summary>
        ///     Determines whether the file is XLSM.
        /// </summary>
        /// <param name="filesToProcess">The files to process.</param>
        /// <returns><c>true</c> if the specified files to process is XLSM; otherwise, <c>false</c>.</returns>
        public static bool IsXlsm(this FileInfo filesToProcess)
        {
            return Path.GetExtension(filesToProcess.FullName).ToLower() ==
                   $".{ExcelReaderFormat.Xlsm.ToString().ToLower()}";
        }

        /// <summary>
        ///     Determines whether the file is XLSX.
        /// </summary>
        /// <param name="filesToProcess">The files to process.</param>
        /// <returns><c>true</c> if the specified files to process is XLSX; otherwise, <c>false</c>.</returns>
        public static bool IsXlsx(this FileInfo filesToProcess)
        {
            return Path.GetExtension(filesToProcess.FullName).ToLower() ==
                   $".{ExcelReaderFormat.Xlsx.ToString().ToLower()}";
        }
    }
}
