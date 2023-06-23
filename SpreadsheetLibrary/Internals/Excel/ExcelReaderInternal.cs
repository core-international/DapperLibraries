using System.Data;
using System.Globalization;
using System;
using System.IO;
using System.Linq;
using NPOI.SS.UserModel;
using SpreadsheetLibrary.Model.Excel;
using SpreadsheetLibrary.Interfaces;
using SpreadsheetLibrary.Internals.Npoi;

namespace SpreadsheetLibrary.Internals.Excel;

internal class ExcelReaderInternal : IExcelReader
{
    public DataTable ToDataTable(byte[] bytes, ExcelReaderOptions? options = null)
    {
#if NET40 || NET35 || NET45 || NET461 || NETSTANDARD
        if (bytes == null) throw new ArgumentNullException("bytes");
#else
        ArgumentNullException.ThrowIfNull(bytes);
#endif
        options = LoadOptions(options);

        using var stream = new MemoryStream(bytes);
        var workbook = LoadWorkbook(stream, options);

        var sheet = LoadSheet(options, workbook);

        return ToDataTable(sheet, options);
    }

    public DataTable ToDataTable(FileInfo path, ExcelReaderOptions? options = null)
    {
        if (string.IsNullOrEmpty(path.FullName))
        {
            throw new ArgumentNullException(nameof(path));
        }

        options = LoadOptions(options);

        IWorkbook workbook;

        using (var stream = new FileStream(path.FullName, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            workbook = LoadWorkbook(stream, options);
        }

        var sheet = LoadSheet(options, workbook);

        return ToDataTable(sheet, options);
    }

    private void LoadHeader(IFormulaEvaluator formulaEvaluator, DataTable dataTable, IRow row,
        ExcelReaderOptions? options)
    {
        for (var columnIndex = 0; columnIndex < row.LastCellNum; columnIndex++)
        {
            var cell = row.GetCell(columnIndex, MissingCellPolicy.CREATE_NULL_AS_BLANK);

            var columnName = Convert.ToString(NpoiHelper.GetCellAsString(cell, formulaEvaluator), CultureInfo.InvariantCulture)
                ?.Trim();

            try
            {
                dataTable.Columns.Add(columnName);
            }
            catch (DuplicateNameException)
            {
                if (options is { AllowDuplicateColumns: false })
                {
                    throw;
                }

                dataTable.Columns.Add(columnName + "_" + Guid.NewGuid().ToString("N"));
            }

            if (options?.MaxColumns != null && cell.ColumnIndex + 1 == options.MaxColumns)
            {
                break;
            }
        }
    }

    private ExcelReaderOptions LoadOptions(ExcelReaderOptions? options)
    {
        if (options == null)
        {
            return new ExcelReaderOptions();
        }

        options.Validate();

        return options;
    }

    private void LoadRow(IFormulaEvaluator formulaEvaluator, DataTable dataTable, IRow row,
        ExcelReaderOptions? options)
    {
        var dataRow = dataTable.NewRow();

        for (var columnIndex = 0; columnIndex < dataTable.Columns.Count; columnIndex++)
        {
            var cell = row.GetCell(columnIndex, MissingCellPolicy.CREATE_NULL_AS_BLANK);
            dataRow[columnIndex] = NpoiHelper.GetCellAsString(cell, formulaEvaluator);
        }

        if (options is { RemoveEmptyRows: true })
        {
            var rowContainsData =
                dataRow.ItemArray.Any(value => value != DBNull.Value && !string.IsNullOrEmpty((string)value));

            if (rowContainsData)
            {
                dataTable.Rows.Add(dataRow);
            }
        }
        else
        {
            dataTable.Rows.Add(dataRow);
        }
    }

    private ISheet LoadSheet(ExcelReaderOptions options, IWorkbook workbook)
    {
        if (!string.IsNullOrEmpty(options.SheetName))
        {
            return workbook.GetSheet(options.SheetName);
        }

        if (options.SheetIndex != null)
        {
            return workbook.GetSheetAt((int)options.SheetIndex);
        }

        return workbook.GetSheetAt(0);
    }

    private IWorkbook LoadWorkbook(Stream stream, ExcelReaderOptions options)
    {
        return options.Format.LoadWorkbook(stream);
    }

    internal static IWorkbook LoadWorkbook(ExcelReaderFormat format, byte[] stream)
    {
        var memoryStream = new MemoryStream(stream);
        var loadWorkbook = format.LoadWorkbook(memoryStream);
        memoryStream.Close();
        return loadWorkbook;
    }

    private DataTable ToDataTable(ISheet sheet, ExcelReaderOptions options)
    {
#if NET40 || NET35 || NET45 || NET461 || NETSTANDARD
        if (sheet == null) throw new ArgumentNullException("bytes");
#else
        ArgumentNullException.ThrowIfNull(sheet);
#endif

        if (sheet.LastRowNum < options.HeaderRowIndex)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "HeaderRowIndex is not valid.");
        }

        var formulaEvaluator = NpoiHelper.GetFormulaEvaluator(sheet.Workbook);

        var dataTable = new DataTable(sheet.SheetName);

        foreach (IRow row in sheet)
        {
            if (row is null || row.RowNum < options.HeaderRowIndex)
            {
                continue;
            }

            if (row.RowNum == options.HeaderRowIndex)
            {
                LoadHeader(formulaEvaluator, dataTable, row, options);
            }
            else
            {
                if (dataTable.Columns.Count == 0)
                {
                    throw new ArgumentException("HeaderRowIndex is not valid.", nameof(options));
                }

                LoadRow(formulaEvaluator, dataTable, row, options);
            }
        }

        return dataTable;
    }
}