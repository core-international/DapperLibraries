#if NET40 || NET35
using System.IO;
#endif

namespace SpreadsheetLibrary.Extensions.BaseTypes;

/// <summary>
///     StreamExtension class.
/// </summary>
public static class StreamExtension
{
    /// <summary>
    ///     Reads the fully.
    /// </summary>
    /// <param name="input">The input.</param>
    /// <returns></returns>
    public static byte[] ReadFully(this Stream input)
    {
        var buffer = new byte[16 * 1024];
        using var ms = new MemoryStream();
        int read;
        while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
        {
            ms.Write(buffer, 0, read);
        }

        return ms.ToArray();
    }
}