using System.Data;
using System.Globalization;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Extensions.Npoi;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Excel;

/// <summary>
///     Class ExcelReader.
/// </summary>
public static class ExcelReader
{
    /// <summary>
    ///     Returns data table object from the excel file with values retrieved as strings.
    /// </summary>
    /// <param name="bytes">Excel file bytes.</param>
    /// <param name="options">Settings you might want to change.</param>
    /// <returns>DataTable.</returns>
    /// <exception cref="System.ArgumentNullException">bytes</exception>
    public static DataTable ToDataTable(byte[] bytes, ExcelReaderOptions? options = null)
    {
        if (bytes == null)
        {
            throw new ArgumentNullException(nameof(bytes));
        }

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
    /// <exception cref="System.ArgumentNullException">path</exception>
    public static DataTable ToDataTable(string path, ExcelReaderOptions? options = null)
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
    private static void LoadHeader(IFormulaEvaluator formulaEvaluator, DataTable dataTable, IRow row,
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
    private static ExcelReaderOptions LoadOptions(ExcelReaderOptions? options)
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
    private static void LoadRow(IFormulaEvaluator formulaEvaluator, DataTable dataTable, IRow row,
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
    private static ISheet LoadSheet(ExcelReaderOptions options, IWorkbook workbook)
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
    /// <exception cref="System.NotSupportedException"></exception>
    private static IWorkbook LoadWorkbook(Stream stream, ExcelReaderOptions options)
    {
        switch (options.Format)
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

    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="options">The options.</param>
    /// <returns>DataTable.</returns>
    /// <exception cref="System.ArgumentNullException">sheet</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">options - HeaderRowIndex is not valid.</exception>
    /// <exception cref="System.ArgumentException">HeaderRowIndex is not valid. - options</exception>
    private static DataTable ToDataTable(ISheet sheet, ExcelReaderOptions options)
    {
        if (sheet is null)
        {
            throw new ArgumentNullException(nameof(sheet));
        }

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