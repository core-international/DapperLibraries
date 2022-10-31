#if NET40 || NET35
using System.IO;
#endif

namespace SpreadsheetLibrary.Interfaces;

/// <summary>
///     IContentHelper interface.
/// </summary>
public interface IContentHelper
{
    /// <summary>
    ///     Copies to.
    /// </summary>
    /// <param name="memoryStream">The memory stream.</param>
    void CopyTo(MemoryStream memoryStream);

    /// <summary>
    ///     Gets the length.
    /// </summary>
    /// <returns>System.Int64.</returns>
    long GetLength();

    /// <summary>
    ///     Determines whether this instance is XLSM.
    /// </summary>
    /// <returns><c>true</c> if this instance is XLSM; otherwise, <c>false</c>.</returns>
    bool IsXlsm();

    /// <summary>
    ///     Determines whether this instance is XLSX.
    /// </summary>
    /// <returns><c>true</c> if this instance is XLSX; otherwise, <c>false</c>.</returns>
    bool IsXlsx();
}