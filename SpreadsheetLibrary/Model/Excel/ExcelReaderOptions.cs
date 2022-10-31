#if NET40 || NET35
using System;
#endif

namespace SpreadsheetLibrary.Model.Excel;

/// <summary>
///     Class ExcelReaderOptions.
/// </summary>
public class ExcelReaderOptions
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ExcelReaderOptions" /> class.
    /// </summary>
    public ExcelReaderOptions()
    {
        Format = ExcelReaderFormat.Xlsx;
        RemoveEmptyRows = true;
        AllowDuplicateColumns = true;
        HeaderRowIndex = 0;
        MaxColumns = null;
    }

    /// <summary>
    ///     Default format is XLSX.
    /// </summary>
    /// <value>The format.</value>
    public ExcelReaderFormat Format { get; set; }

    /// <summary>
    ///     The index of the excel sheet that you want to convert to a data table object.
    ///     Setting SheetIndex with SheetName will throw an exception.
    ///     If SheetName is not set, the default value is 0.
    /// </summary>
    /// <value>The index of the sheet.</value>
    public int? SheetIndex { get; set; }

    /// <summary>
    ///     The name of the excel sheet that you want to convert to a data table object.
    ///     Setting SheetName with SheetIndex will throw an exception.
    /// </summary>
    /// <value>The name of the sheet.</value>
    public string? SheetName { get; set; }

    /// <summary>
    ///     Default value is null. I recommend setting this value so that you don't accidentally load empty columns.
    /// </summary>
    /// <value>The maximum columns.</value>
    public int? MaxColumns { get; set; }

    /// <summary>
    ///     Default value is 0.
    /// </summary>
    /// <value>The index of the header row.</value>
    public int? HeaderRowIndex { get; set; }

    /// <summary>
    ///     Default value is true.
    /// </summary>
    /// <value><c>true</c> if [remove empty rows]; otherwise, <c>false</c>.</value>
    public bool RemoveEmptyRows { get; set; }

    /// <summary>
    ///     Default value is true.
    /// </summary>
    /// <value><c>true</c> if [allow duplicate columns]; otherwise, <c>false</c>.</value>
    public bool AllowDuplicateColumns { get; set; }

    /// <summary>
    ///     Validates this instance.
    /// </summary>
    /// <exception cref="System.ArgumentException">
    ///     SheetName and SheetIndex cannot be defined at once, please choose one or the
    ///     other.
    /// </exception>
    /// <exception cref="System.ArgumentException">Format is not valid ExcelReaderFormat type.</exception>
    public void Validate()
    {
        if (!string.IsNullOrEmpty(SheetName) && SheetIndex != null)
        {
            throw new ArgumentException(
                "SheetName and SheetIndex cannot be defined at once, please choose one or the other.");
        }

        if (!Enum.IsDefined(typeof(ExcelReaderFormat), Format))
        {
            throw new ArgumentException("Format is not valid ExcelReaderFormat type.");
        }
    }
}