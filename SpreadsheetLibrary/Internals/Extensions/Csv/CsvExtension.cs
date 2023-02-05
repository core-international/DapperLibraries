using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SpreadsheetLibrary.Csv;

namespace SpreadsheetLibrary.Internals.Extensions.Csv;

/// <summary>
///     CsvExtension class.
/// </summary>
internal static class CsvExtension
{
    private const string DoubleDoubleQuote = "\"\"";
    private const string DoubleQuote = "\"";
    private const string CrLf = "\r\n";
    private const string Lf = "\n";
    private const string Cr = "\r";

    /// <summary>
    ///     Cleans the value.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="value">The value.</param>
    /// <returns></returns>
    public static string CleanValue(this CultureInfo culture, string value)
    {
        value = value.Replace(CrLf, Lf).Replace(Cr, Lf);
        if (value.Contains(DoubleQuote) || value.Contains(Lf) || value.Contains(culture.TextInfo.ListSeparator))
        {
            if (!(value.StartsWith(DoubleQuote) && value.EndsWith(DoubleQuote)))
            {
                value = value.Replace(DoubleQuote, DoubleDoubleQuote);
                value = $"\"{value}\"";
            }
        }

        return value;
    }

    /// <summary>
    ///     Cleans the values.
    /// </summary>
    /// <param name="valuesToClean">The values to clean.</param>
    /// <param name="culture">The culture.</param>
    /// <returns></returns>
    public static string[] CleanValues(this IEnumerable<string> valuesToClean, CultureInfo culture)
    {
        var values = valuesToClean.ToArray();
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = culture.CleanValue(values[index]);
        }

        return values;
    }

    /// <summary>
    ///     Converts CSV to data set.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this CultureInfo culture, FileInfo filePath)
    {
        return new Func<Task<DataSet>>(() => ToDataSetAsync(culture, filePath)).Run().Result;
    }

    /// <summary>
    ///     Converts CSV to data set.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="bytes">The bytes.</param>
    /// <returns></returns>
    public static DataSet ToDataSet(this CultureInfo culture, string tableName, byte[] bytes)
    {
        return new Func<Task<DataSet>>(() => ToDataSetAsync(culture, tableName, bytes)).Run().Result;
    }

    /// <summary>
    ///     Converts CSV to data set.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns>DataSet.</returns>
    public static Task<DataSet> ToDataSetAsync(this CultureInfo culture, FileInfo filePath)
    {
        var dataTable = culture.ToDataTable(filePath);
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        dataSet.Tables.Add(dataTable);
        return dataSet.FromResult();
    }

    /// <summary>
    ///     Converts CSV to data set.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="bytes">The bytes.</param>
    /// <returns></returns>
    public static Task<DataSet> ToDataSetAsync(this CultureInfo culture, string tableName, byte[] bytes)
    {
        var dataTable = culture.ToDataTable(bytes, tableName);
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        dataSet.Tables.Add(dataTable);
        return dataSet.FromResult();
    }

    /// <summary>
    ///     Converts CSV to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns></returns>
    public static DataTable ToDataTable(this CultureInfo culture, FileInfo filePath)
    {
        return new Func<Task<DataTable>>(() => ToDataTableAsync(culture, filePath)).Run().Result;
    }

    /// <summary>
    ///     Converts CSV stream to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="bytes">The bytes.</param>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public static DataTable ToDataTable(this CultureInfo culture, byte[] bytes, string tableName)
    {
        return new Func<Task<DataTable>>(() => ToDataTableAsync(culture, bytes, tableName)).Run().Result;
    }

    /// <summary>
    ///     Converts CSV to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns>DataTable.</returns>
    public static Task<DataTable> ToDataTableAsync(this CultureInfo culture, FileInfo filePath)
    {
        var memoryStream = new MemoryStream();
        filePath.CopyTo(memoryStream);
        memoryStream.Close();
        var readAllBytes = memoryStream.GetBuffer();
        return culture.ToDataTable(readAllBytes, Path.GetFileNameWithoutExtension(filePath.FullName)).FromResult();
    }

    /// <summary>
    ///     Converts CSV stream to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="bytes">The bytes.</param>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public static Task<DataTable> ToDataTableAsync(this CultureInfo culture, byte[] bytes, string tableName)
    {
        var decoded = EncodingDetector.Decode(bytes);
        var dataTable = CsvHandler.ToDataTable(culture, decoded);
        dataTable.TableName = tableName;
        return dataTable.FromResult();
    }

    /// <summary>
    ///     Gets the cleaned values.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="reader">The reader.</param>
    /// <returns></returns>
    internal static List<string>? GetCleanedValues(CultureInfo culture, TextReader reader)
    {
        var readLine = reader.ReadLine();
        while ((readLine ?? string.Empty).CountContains(DoubleQuote) % 2 == 1)
        {
            var line = reader.ReadLine();
            if (line == null)
            {
                break;
            }

            readLine += $"{Lf}{line}";
        }

        var strings = readLine?.Split(new[] { culture.TextInfo.ListSeparator }, StringSplitOptions.None)
            .ToArray();
        var cleanEscapedComma = strings != null
            ? CommaHandler.CleanEscapedComma(strings.ToList(), CultureInfo.InvariantCulture)
            : null;
        return cleanEscapedComma
            ?.Select(i =>
            {
                i = i.StartsWith(DoubleQuote) ? i.Substring(1) : i;
                i = i.EndsWith(DoubleQuote) ? i.Substring(0, i.Length - 1) : i;
                return i;
            }).Select(i => i.Replace(DoubleDoubleQuote, DoubleQuote)).ToList();
    }
}