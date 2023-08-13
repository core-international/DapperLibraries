using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.Extensions.Logging;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Excel;

namespace SpreadsheetLibrary.Npoi;

internal static class NpoiHelper
{
    public static IWorkbook CreateNewWorkbook(IWorkbook? workbook, string defaultSheetName, int rowNumber,
        int columnNumber, bool isXlsx = false)
    {
        workbook ??= ExcelHandler.CreateNewWorkbook(isXlsx);

        if (string.IsNullOrEmpty(defaultSheetName))
        {
            defaultSheetName = "Sheet";
        }

        var sheet = workbook.GetSheet(defaultSheetName) ?? workbook.CreateSheet(defaultSheetName);
        for (var i = 0; i < rowNumber; i++)
        {
            var r = sheet?.CreateRow(i);
            for (var j = 0; j < columnNumber; j++)
            {
                r?.CreateCell(j);
            }
        }

        return workbook;
    }

    public static ICellStyle CreateStyle(IWorkbook workbook, short fillForegroundColor = -1, bool isBold = false)
    {
        var style = workbook.CreateCellStyle();
        if (isBold)
        {
            var boldFont = workbook.CreateFont();
            boldFont.IsBold = isBold;
            style.SetFont(boldFont);
        }

        style.BorderBottom = BorderStyle.Medium;
        if (fillForegroundColor >= 0)
        {
            style.FillForegroundColor = fillForegroundColor;
            style.FillPattern = FillPattern.SolidForeground;
        }

        return style;
    }

    public static void FillWorkbook(IWorkbook workbook, ISheet sheet, DataTable table, bool autosizeColumns = true,
        bool colorateColumnNames = true)
    {
        if (sheet.GetRow(0) == null)
        {
            sheet.CreateRow(0);
        }

        var read = table.Rows.Count > 0;
        var row = sheet.GetRow(0);
        var font = workbook.CreateFont();
        font.IsBold = true;
        for (var j = 0; j < table.Columns.Count; j++)
        {
            if (sheet.GetRow(0).GetCell(j) == null)
            {
                sheet.GetRow(0).CreateCell(j);
            }

            if (colorateColumnNames)
            {
                var cell = row.GetCell(j);

                IRichTextString richString;
                if (workbook is HSSFWorkbook)
                {
                    richString = new HSSFRichTextString(table.Columns[j].ColumnName);
                }
                else
                {
                    richString = new XSSFRichTextString(table.Columns[j].ColumnName);
                }

                richString.ApplyFont(font);
                cell.SetCellValue(richString);
            }
            else
            {
                var cell = row.GetCell(j);

                cell.SetCellValue(table.Columns[j].ColumnName);
            }

            if (autosizeColumns)
            {
                sheet.AutoSizeColumn(j);
            }
        }

        if (read)
        {
            var i = 0;

            var collector = new Collector();
            TaskEx.Run(collector.DoCollectAsync);
            do
            {
                if (sheet.GetRow(i + 1) == null)
                {
                    sheet.CreateRow(i + 1);
                }

                for (var j = 0; j < table.Columns.Count; j++)
                {
                    var sheetRow = sheet.GetRow(i + 1);
                    if (sheetRow.GetCell(j) == null)
                    {
                        sheetRow.CreateCell(j);
                    }

                    if (table.Rows[i][j] != null)
                    {
                        var cell = sheetRow.GetCell(j);
                        var value = table.Rows[i][j].ToString();
                        if (value.EndsWith(" 00:00:00"))
                        {
                            value = value.Substring(0, value.Length - " 00:00:00".Length);
                        }

                        cell.SetCellValue(table.Rows[i][j] == null ? null : value);
                    }
                }

                i++;
            } while (i < table.Rows.Count);

            collector.Finished = true;
        }

        if (autosizeColumns)
        {
            for (var j = 0; j < table.Columns.Count; j++)
            {
                sheet.AutoSizeColumn(j);
            }
        }

        GC.Collect();
        GC.Collect();
    }

    public static IWorkbook FillWorkbookFromDataTable(IWorkbook? workbook, string sheetName, DataTable dataTable, bool isXlsx, bool autoSizeColumns = true, bool colorColumnNames = true)
    {
        workbook = workbook == null
            ? CreateNewWorkbook(ExcelHandler.CreateNewWorkbook(isXlsx), sheetName, 0, dataTable.Columns.Count)
            : CreateNewWorkbook(workbook, sheetName, 0, dataTable.Columns.Count);

        var sheet = workbook.GetSheet(sheetName);
        FillWorkbook(workbook, sheet, dataTable, autoSizeColumns, colorColumnNames);
        return workbook;
    }

    public static object? GetCellAsString(ICell? cell, IFormulaEvaluator? formulaEvaluator = null)
    {
        if (cell is null || cell.CellType == CellType.Blank || cell.CellType == CellType.Error)
        {
            return null;
        }

        if (cell.CellType == CellType.Numeric)
        {
            if (DateUtil.IsCellDateFormatted(cell))
            {
                return cell.DateCellValue.ToString(CultureInfo.InvariantCulture);
            }

            return cell.NumericCellValue.ToString(CultureInfo.InvariantCulture);
        }

        if (cell.CellType == CellType.String)
        {
            return cell.StringCellValue;
        }

        if (cell.CellType == CellType.Boolean)
        {
            return cell.BooleanCellValue;
        }

        if (cell.CellType == CellType.Formula)
        {
            var evaluatedCellValue = formulaEvaluator?.Evaluate(cell);

            if (evaluatedCellValue != null)
            {
                if (evaluatedCellValue.CellType == CellType.Blank ||
                    evaluatedCellValue.CellType == CellType.Error)
                {
                    return null;
                }

                if (evaluatedCellValue.CellType == CellType.Numeric)
                {
                    if (DateUtil.IsCellDateFormatted(cell))
                    {
                        return cell.DateCellValue.ToString(CultureInfo.InvariantCulture);
                    }

                    return evaluatedCellValue.NumberValue.ToString(CultureInfo.InvariantCulture);
                }

                if (evaluatedCellValue.CellType == CellType.Boolean)
                {
                    return evaluatedCellValue.BooleanValue.ToString();
                }

                if (evaluatedCellValue.CellType == CellType.String)
                {
                    return evaluatedCellValue.StringValue;
                }

                return evaluatedCellValue.FormatAsString();
            }

            return cell.ToString();
        }

        return cell.ToString();
    }

    public static IFormulaEvaluator GetFormulaEvaluator(IWorkbook workbook)
    {
        if (workbook == null)
        {
            throw new ArgumentNullException(nameof(workbook));
        }

        if (workbook is HSSFWorkbook)
        {
            return new HSSFFormulaEvaluator(workbook);
        }

        if (!(workbook is XSSFWorkbook))
        {
            throw new NotSupportedException();
        }

        return new XSSFFormulaEvaluator(workbook);
    }

    public static IWorkbook GetWorkbookFromDataTable(IWorkbook sourceWorkbook, string sheetName,
        DataTable dataTable, short fillForegroundColor = HSSFColor.Blue.Index, bool isBold = true)
    {
        var workbook = CreateNewWorkbook(sourceWorkbook, sheetName, 0, dataTable.Columns.Count);
        var sheet = workbook.GetSheet(sheetName);
        InsertRows(sheet, 0, dataTable.Rows.Count - 1);
        var row = sheet.GetRow(0);
        for (var i = 0; i < dataTable.Columns.Count; i++)
        {
            var cell = row.Cells[i] ?? row.CreateCell(i);
            cell.SetCellValue(dataTable.Columns[i].ColumnName);
            cell.CellStyle = CreateStyle(workbook, fillForegroundColor, isBold);
        }

        for (var r = 0; r < dataTable.Rows.Count; r++)
            for (var i = 0; i < dataTable.Columns.Count; i++)
            {
                var cell = row.Cells[i] ?? row.CreateCell(i);
                cell.SetCellValue(dataTable.Rows[r][i].ToString());
            }

        return workbook;
    }

    public static void InsertRows(ISheet sheet, int fromRowIndex, int rowCount)
    {
        if (sheet is HSSFSheet)
        {
            ((HSSFSheet)sheet).ShiftRows(fromRowIndex, sheet.LastRowNum, rowCount, true, false, true);
        }
        else
        {
            sheet.ShiftRows(fromRowIndex, sheet.LastRowNum, rowCount);
        }

        for (var rowIndex = fromRowIndex; rowIndex < fromRowIndex + rowCount; rowIndex++)
        {
            var rowSource = sheet.GetRow(rowIndex + rowCount);
            var rowInsert = sheet.CreateRow(rowIndex);
            rowInsert.Height = rowSource.Height;
            for (var colIndex = 0; colIndex < rowSource.LastCellNum; colIndex++)
            {
                var cellSource = rowSource.GetCell(colIndex);
                var cellInsert = rowInsert.CreateCell(colIndex);
                if (cellSource != null)
                {
                    cellInsert.CellStyle = cellSource.CellStyle;
                }
            }
        }
    }

    public static void SaveWorkbookToFile(IWorkbook workbook, string fileName, ILogger? logger = null)
    {
        try
        {
            using var fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write);
            workbook.Write(fs);
        }
        catch
        {
            logger?.LogInformation($"The file '{fileName}' was not saved.");
        }
    }

    public static byte[]? SaveWorkbookToFile(IWorkbook workbook, ILogger? logger = null)
    {
        try
        {
            var fs = new MemoryStream();
            workbook.Write(fs);
            fs.Close();
            return fs.GetBuffer();
        }
        catch
        {
            logger?.LogInformation($"The workbook was not saved.");
        }

        return null;
    }

    public static void SaveWorkbookToStream(this IWorkbook workbook, Stream stream)
    {
        workbook.Write(stream);
        stream.Close();
    }

    public static void SaveWorksheetToFile(IWorkbook? workbookFromDataTable, string sheetName, DataTable dataTable,
        string fileName, bool isXlsx, ILogger? logger = null)
    {
        workbookFromDataTable = FillWorkbookFromDataTable(workbookFromDataTable, sheetName, dataTable, isXlsx);

        SaveWorkbookToFile(workbookFromDataTable, fileName, logger);
    }

    public static byte[]? SaveWorksheetToFile(IWorkbook? workbookFromDataTable, string sheetName, DataTable dataTable, bool isXlsx, ILogger? logger = null)
    {
        workbookFromDataTable = FillWorkbookFromDataTable(workbookFromDataTable, sheetName, dataTable, isXlsx);

        return SaveWorkbookToFile(workbookFromDataTable, logger);
    }

    public static IWorkbook LoadWorkbook(this ExcelReaderFormat format, Stream stream)
    {
#if NET35 || NET40
        ZipConstants.DefaultCodePage = Encoding.UTF8.CodePage;
#endif
        switch (format)
        {
            case ExcelReaderFormat.Xlsx:
                return new XSSFWorkbook(stream);

            case ExcelReaderFormat.Xls:
                return new HSSFWorkbook(stream);

            case ExcelReaderFormat.Xlsm:
                return new XSSFWorkbook(stream);
        }

        throw new NotSupportedException();
    }

    public static IWorkbook? ToExcel(this DataSet dataset, bool isXlsx, bool autosizeColumns = true,
        bool colorColumnNames = true)
    {
        IWorkbook? workbook = null;
        foreach (DataTable table in dataset.Tables)
        {
            if (table.TableName.Length > 30)
            {
                table.TableName =
                    $"{table.TableName.Substring(0, 3)}..{table.TableName.Substring(table.TableName.Length - 25)}";
            }
            workbook = CreateNewWorkbook(workbook, table.TableName,
                table.Rows.Count, table.Columns.Count, isXlsx);
            workbook = FillWorkbookFromDataTable(workbook, table.TableName,
                table, autosizeColumns, colorColumnNames);
        }

        return workbook;
    }
}