#if NET40 || NET35
using System.IO;
#endif
using System.Text;

namespace SpreadsheetLibrary.Csv;

public class EncodingDetector
{
    /// <summary>
    /// Determines a text file's encoding by analyzing its byte order mark (BOM).
    /// Defaults to UTF7 when detection of the text file's endianness fails.
    /// </summary>
    /// <param name="filename">The text file to analyze.</param>
    /// <returns>The detected encoding.</returns>
    public static Encoding GetEncoding(string filename)
    {
        // Read the BOM
        var bom = new byte[4];
        using (var file = new FileStream(filename, FileMode.Open, FileAccess.Read))
        {
            file.Read(bom, 0, 4);
        }

        // Analyze the BOM
        if (bom[0] == 0x2b && bom[1] == 0x2f && bom[2] == 0x76)
        {
            return Encoding.UTF7;
        }

        if (bom[0] == 0xef && bom[1] == 0xbb && bom[2] == 0xbf)
        {
            return Encoding.UTF8;
        }

        if (bom[0] == 0xff && bom[1] == 0xfe && bom[2] == 0 && bom[3] == 0)
        {
            return Encoding.UTF32; //UTF-32LE
        }

        if (bom[0] == 0xff && bom[1] == 0xfe)
        {
            return Encoding.Unicode; //UTF-16LE
        }

        if (bom[0] == 0xfe && bom[1] == 0xff)
        {
            return Encoding.BigEndianUnicode; //UTF-16BE
        }

        if (bom[0] == 0 && bom[1] == 0 && bom[2] == 0xfe && bom[3] == 0xff)
        {
            return new UTF32Encoding(true, true); //UTF-32BE
        }

        // We actually have no idea what the encoding is if we reach this point, so
        // you may wish to return null instead of defaulting to UTF8

        return Encoding.UTF8;
    }

    /// <summary>
    /// Encodes the specified text.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="codepage">The codepage.</param>
    /// <returns></returns>
    public static byte[] Encode(string text, int codepage = 1252)
    {
        return Encoding.GetEncoding(codepage).GetBytes(text);
    }

    /// <summary>
    /// Decodes the specified data.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="codepage">The codepage.</param>
    /// <returns></returns>
    public static string Decode(byte[] data, int codepage = 1252)
    {
        return Encoding.GetEncoding(codepage).GetString(data);
    }

#if !NETFRAMEWORK
    /// <summary>
    /// Initializes the <see cref="EncodingDetector"/> class.
    /// </summary>
    static EncodingDetector()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }
#endif
}