using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SpreadsheetLibrary.Csv;
using SpreadsheetLibrary.Extensions.BaseTypes;

namespace SpreadsheetLibrary.Extensions.Csv;

/// <summary>
///     CsvExtension class.
/// </summary>
public static class CsvExtension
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
            values[index] = CleanValue(culture, values[index]);
        }

        return values;
    }

    /// <summary>
    ///     Convert the string containing CSV to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="csvContent">The CSV content.</param>
    /// <returns></returns>
    public static DataTable CsvContentToDataTable(this CultureInfo culture, string csvContent)
    {
        using var sr = new StringReader(csvContent);
        var dt = ToDataTable(culture, sr);
        return dt;
    }

    /// <summary>
    ///     Converts CSV to data set.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns>DataSet.</returns>
    public static DataSet ToDataSet(this CultureInfo culture, string filePath)
    {
        var dataTable = culture.ToDataTable(filePath);
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        dataSet.Tables.Add(dataTable);
        return dataSet;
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
        var dataTable = culture.ToDataTable(tableName, bytes);
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        dataSet.Tables.Add(dataTable);
        return dataSet;
    }

    /// <summary>
    ///     Converts CSV to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns>DataTable.</returns>
    public static DataTable ToDataTable(this CultureInfo culture, string filePath)
    {
        var memoryStream = new MemoryStream();
        new FileInfo(filePath).CopyTo(memoryStream);
        memoryStream.Close();
        var readAllBytes = memoryStream.GetBuffer();
        return ToDataTable(culture, Path.GetFileNameWithoutExtension(filePath), readAllBytes);
    }

    /// <summary>
    ///     Converts CSV stream to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="tableName"></param>
    /// <param name="bytes">The bytes.</param>
    /// <returns></returns>
    public static DataTable ToDataTable(this CultureInfo culture, string tableName, byte[] bytes)
    {
        var decoded = EncodingDetector.Decode(bytes);
        var dataTable = CsvContentToDataTable(culture, decoded);
        dataTable.TableName = tableName;
        return dataTable;
    }

    /// <summary>
    ///     Converts to datatable.
    /// </summary>
    /// <param name="csv">The CSV.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <returns></returns>
    public static DataTable ToDataTable(this string csv, CultureInfo? cultureInfo = null)
    {
        using var stringReader = new StringReader(csv);
        return cultureInfo.ToDataTable(stringReader);
    }

    /// <summary>
    ///     Converts CSV to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="reader">The reader.</param>
    /// <returns></returns>
    public static DataTable ToDataTable(this CultureInfo? culture, TextReader? reader)
    {
        culture ??= CultureInfo.CurrentCulture;
        var table = new DataTable();
        if (reader == null)
        {
            return table;
        }

        var headers = GetCleanedValues(culture, reader);
        if (headers == null || headers.Count == 0)
        {
            return table;
        }

        foreach (var header in headers)
        {
            table.Columns.Add(header);
        }

        while (GetCleanedValues(culture, reader) is { } line)
        {
			if (line != null && line.Count == 0)
            {
                break;
            }   
			if (line != null && line.All(item=>string.IsNullOrEmpty(item?.Replace("\0",""))))
            {
                continue;
            }   
            var values = line;
            var dr = table.NewRow();
            for (var i = 0; i < Math.Min(headers.Count, values.Count); i++)
            {
                dr[i] = values[i];
            }

            table.Rows.Add(dr);
        }

        return table;
    }

    /// <summary>
    ///     Gets the cleaned values.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="reader">The reader.</param>
    /// <returns></returns>
    private static List<string>? GetCleanedValues(CultureInfo culture, TextReader reader)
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
        var cleanEscapedComma = strings
            ?.CleanEscapedComma(CultureInfo.InvariantCulture);
        return cleanEscapedComma
            ?.Select(i =>
            {
                i = i.StartsWith(DoubleQuote) ? i.Substring(1) : i;
                i = i.EndsWith(DoubleQuote) ? i.Substring(0, i.Length - 1) : i;
                return i;
            }).Select(i => i.Replace(DoubleDoubleQuote, DoubleQuote)).ToList();
    }
}