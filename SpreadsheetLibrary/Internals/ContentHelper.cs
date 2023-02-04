using System.IO;
using SpreadsheetLibrary.Extensions.BaseTypes;
using SpreadsheetLibrary.Internals.Extensions;
using SpreadsheetLibrary.Internals.Interfaces;
using SpreadsheetLibrary.Model.Excel;

namespace SpreadsheetLibrary.Internals;

/// <summary>
///     ContentHelper class.
/// </summary>
/// <seealso cref="Interfaces.IContentHelper" />
internal class ContentHelper : IContentHelper
{
    /// <summary>
    ///     The information
    /// </summary>
    private readonly FileInfo _info;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentHelper" /> class.
    /// </summary>
    /// <param name="info">The information.</param>
    public ContentHelper(FileInfo info)
    {
        _info = info;
    }

    /// <summary>
    ///     Gets the length.
    /// </summary>
    /// <returns>System.Int64.</returns>
    public long GetLength()
    {
        return _info.Length;
    }

    /// <summary>
    ///     Copies to.
    /// </summary>
    /// <param name="memoryStream">The memory stream.</param>
    public void CopyTo(MemoryStream memoryStream)
    {
        _info.CopyTo(memoryStream);
    }

    /// <summary>
    ///     Determines whether this instance is XLSM.
    /// </summary>
    /// <returns><c>true</c> if this instance is XLSM; otherwise, <c>false</c>.</returns>
    public bool IsXlsm()
    {
        return _info.FullName.ToLower().EndsWith($".{ExcelReaderFormat.Xlsm.ToString().ToLower()}");
    }

    /// <summary>
    ///     Determines whether this instance is XLSX.
    /// </summary>
    /// <returns><c>true</c> if this instance is XLSX; otherwise, <c>false</c>.</returns>
    public bool IsXlsx()
    {
        return _info.FullName.ToLower().EndsWith($".{ExcelReaderFormat.Xlsx.ToString().ToLower()}");
    }
}