using System;
using System.IO;

namespace SpreadsheetLibrary.Internals.Extensions;

/// <summary>
/// LockedFiles class.
/// </summary>
internal static class LockedFiles
{
    /// <summary>
    /// Makes a copy of a file that was locked for usage in an other host application.
    /// </summary>
    /// <param name="sourceFile">The file.</param>
    /// <param name="copyTarget">The copy target.</param>
    /// <returns> String with path to the file. </returns>
    public static string CopyLocked(this FileInfo sourceFile, string? copyTarget = null)
    {
        if (sourceFile is null)
        {
            throw new ArgumentNullException(nameof(sourceFile));
        }

        if (!sourceFile.Exists)
        {
            throw new InvalidOperationException($"Parameter {nameof(sourceFile)}: File should already exist!");
        }

        return CopyLocked(sourceFile.FullName, copyTarget);
    }

    /// <summary>
    /// Makes a copy of a file that was locked for usage in an other host application.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="copyTarget">The copy target.</param>
    /// <returns> String with path to the file. </returns>
    internal static string CopyLocked(string fileName, string? copyTarget = null)
    {
#if NET35
        if (string.IsNullOrEmpty(copyTarget))
#else
        if (string.IsNullOrWhiteSpace(copyTarget))
#endif
        {
            copyTarget = Path.GetTempFileName();
            copyTarget = Path.ChangeExtension(copyTarget, Path.GetExtension(fileName));
        }

        using var inputFile = new FileStream(fileName, FileMode.Open,
            FileAccess.Read, FileShare.ReadWrite);
        using var outputFile = new FileStream(copyTarget, FileMode.Create);
        inputFile.CopyTo(outputFile, 0x10000);

        return copyTarget!;
    }
}