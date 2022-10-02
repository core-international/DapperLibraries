#if NET40
using System;
using System.Linq;
using System.IO;
#endif
using System.Data;
using System.Globalization;
using SpreadsheetLibrary.Csv;
using SpreadsheetLibrary.Extensions.BaseTypes;
using SpreadsheetLibrary.Interfaces;

namespace SpreadsheetLibrary.Extensions.Csv;

/// <summary>
///     CsvExtension class.
/// </summary>
public static class CsvExtension
{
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
    /// Converts CSV to data set.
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
    /// Converts CSV stream to data table.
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
    /// Convert the string containing CSV to data table.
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
    /// Converts CSV to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="sr">The sr.</param>
    /// <returns></returns>
    public static DataTable ToDataTable(this CultureInfo culture, TextReader? sr)
    {
        var dt = new DataTable();
        if (sr == null)
        {
            return dt;
        }

        var headers = sr.ReadLine()?.Split(new[] { culture.TextInfo.ListSeparator }, StringSplitOptions.None).ToList();
        if (headers == null)
        {
            return dt;
        }

        headers.CleanEscapedComma();
        foreach (var header in headers)
        {
            dt.Columns.Add(header);
        }

        while (sr.ReadLine() is { } line)
        {
            var values = line.Split(new[] { culture.TextInfo.ListSeparator }, StringSplitOptions.None).ToList();
            values.CleanEscapedComma();
            var dr = dt.NewRow();
            for (var i = 0; i < Math.Min(headers.Count, values.Count); i++)
            {
                dr[i] = values[i];
            }

            dt.Rows.Add(dr);
        }

        return dt;
    }

}