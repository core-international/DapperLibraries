using System.Data;
using System.Globalization;
using System;
using System.IO;
using System.Linq;
using NPOI.SS.UserModel;
using SpreadsheetLibrary.Extensions.Excel;
using SpreadsheetLibrary.Model.Excel;
using SpreadsheetLibrary.Internals.Extensions.Npoi;
using SpreadsheetLibrary.Internals.Interfaces;

namespace SpreadsheetLibrary.Internals;

/// <summary>
///     Class ExcelReaderInternal.
/// </summary>
internal class ExcelReaderInternal : IExcelReader
{
    /// <summary>
    ///     Returns data table object from the excel file with values retrieved as strings.
    /// </summary>
    /// <param name="bytes">Excel file bytes.</param>
    /// <param name="options">Settings you might want to change.</param>
    /// <returns>DataTable.</returns>
    /// <exception cref="ArgumentNullException">bytes</exception>
    public DataTable ToDataTable(byte[] bytes, ExcelReaderOptions? options = null)
    {
#if NET40 || NET35 || NET45 || NET461 || NETSTANDARD
        if(bytes==null) throw new ArgumentNullException("bytes");
#else
        ArgumentNullException.ThrowIfNull(bytes);
#endif
        options = LoadOptions(options);

        using var stream = new MemoryStream(bytes);
        var workbook = LoadWorkbook(stream, options);

        var sheet = LoadSheet(options, workbook);

        return ToDataTable(sheet, options);
    }

    /// <summary>
    ///     Returns data table object from the excel file with values retrieved as strings.
    /// </summary>
    /// <param name="path">Relative or absolute path to the excel file.</param>
    /// <param name="options">Settings you might want to change.</param>
    /// <returns>DataTable.</returns>
    /// <exception cref="ArgumentNullException">path</exception>
    public DataTable ToDataTable(string path, ExcelReaderOptions? options = null)
    {
        if (string.IsNullOrEmpty(path))
        {
            throw new ArgumentNullException(nameof(path));
        }

        options = LoadOptions(options);

        IWorkbook workbook;

        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            workbook = LoadWorkbook(stream, options);
        }

        var sheet = LoadSheet(options, workbook);

        return ToDataTable(sheet, options);
    }

    /// <summary>
    ///     Loads the header.
    /// </summary>
    /// <param name="formulaEvaluator">The formula evaluator.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="row">The row.</param>
    /// <param name="options">The options.</param>
    private void LoadHeader(IFormulaEvaluator formulaEvaluator, DataTable dataTable, IRow row,
        ExcelReaderOptions? options)
    {
        for (var columnIndex = 0; columnIndex < row.LastCellNum; columnIndex++)
        {
            var cell = row.GetCell(columnIndex, MissingCellPolicy.CREATE_NULL_AS_BLANK);

            var columnName = Convert.ToString(cell.GetCellAsString(formulaEvaluator), CultureInfo.InvariantCulture)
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

    /// <summary>
    ///     Loads the options.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <returns>ExcelReaderOptions.</returns>
    private ExcelReaderOptions LoadOptions(ExcelReaderOptions? options)
    {
        if (options == null)
        {
            return new ExcelReaderOptions();
        }

        options.Validate();

        return options;
    }

    /// <summary>
    ///     Loads the row.
    /// </summary>
    /// <param name="formulaEvaluator">The formula evaluator.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="row">The row.</param>
    /// <param name="options">The options.</param>
    private void LoadRow(IFormulaEvaluator formulaEvaluator, DataTable dataTable, IRow row,
        ExcelReaderOptions? options)
    {
        var dataRow = dataTable.NewRow();

        for (var columnIndex = 0; columnIndex < dataTable.Columns.Count; columnIndex++)
        {
            var cell = row.GetCell(columnIndex, MissingCellPolicy.CREATE_NULL_AS_BLANK);
            dataRow[columnIndex] = cell.GetCellAsString(formulaEvaluator);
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

    /// <summary>
    ///     Loads the sheet.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="workbook">The workbook.</param>
    /// <returns>ISheet.</returns>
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

    /// <summary>
    ///     Loads the workbook.
    /// </summary>
    /// <param name="stream">The stream.</param>
    /// <param name="options">The options.</param>
    /// <returns>IWorkbook.</returns>
    /// <exception cref="NotSupportedException"></exception>
    private IWorkbook LoadWorkbook(Stream stream, ExcelReaderOptions options)
    {
        return options.Format.LoadWorkbook(stream);
    }

    /// <summary>
    ///     Loads the workbook.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="stream">The stream.</param>
    /// <returns></returns>
    internal static IWorkbook LoadWorkbook(ExcelReaderFormat format, byte[] stream)
    {
        var memoryStream = new MemoryStream(stream);
        var loadWorkbook = format.LoadWorkbook(memoryStream);
        memoryStream.Close();
        return loadWorkbook;
    }

    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="options">The options.</param>
    /// <returns>DataTable.</returns>
    /// <exception cref="ArgumentNullException">sheet</exception>
    /// <exception cref="ArgumentOutOfRangeException">options - HeaderRowIndex is not valid.</exception>
    /// <exception cref="ArgumentException">HeaderRowIndex is not valid. - options</exception>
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

        var formulaEvaluator = sheet.Workbook.GetFormulaEvaluator();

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