using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using SpreadsheetLibrary.Csv;

namespace SpreadsheetLibrary.Extensions.Csv;

extern alias bt;

internal static class CsvExtension
{
    private const string DoubleDoubleQuote = "\"\"";
    private const string DoubleQuote = "\"";
    private const string CrLf = "\r\n";
    private const string Lf = "\n";
    private const string Cr = "\r";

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

    public static string[] CleanValues(this IEnumerable<string> valuesToClean, CultureInfo culture)
    {
        var values = valuesToClean.ToArray();
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = culture.CleanValue(values[index]);
        }

        return values;
    }

    public static DataSet? ToDataSet(this CultureInfo culture, FileInfo filePath)
    {
        var task = new Func<Task<DataSet>>(() => ToDataSetAsync(culture, filePath)).Run();
        WaiterContainer.Instance.Waiter.WaitForTask(task);
        return task.Result;
    }

    public static DataSet? ToDataSet(this CultureInfo culture, string tableName, byte[] bytes)
    {
        var task = new Func<Task<DataSet>>(() => ToDataSetAsync(culture, tableName, bytes)).Run();
        WaiterContainer.Instance.Waiter.WaitForTask(task);
        return task.Result;
    }

    public static Task<DataSet> ToDataSetAsync(this CultureInfo culture, FileInfo filePath)
    {
        var dataTable = culture.ToDataTable(filePath);
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        if (dataTable != null)
        {
            dataSet.Tables.Add(dataTable);
        }

        return dataSet.FromResult();
    }

    public static Task<DataSet> ToDataSetAsync(this CultureInfo culture, string tableName, byte[] bytes)
    {
        var dataTable = culture.ToDataTable(bytes, tableName);
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        if (dataTable != null)
        {
            dataSet.Tables.Add(dataTable);
        }

        return dataSet.FromResult();
    }

    public static DataTable? ToDataTable(this CultureInfo culture, FileInfo filePath)
    {
        var task = new Func<Task<DataTable>>(() => ToDataTableAsync(culture, filePath)).Run();
        WaiterContainer.Instance.Waiter.WaitForTask(task);
        return task.Result;
    }

    public static DataTable? ToDataTable(this CultureInfo culture, byte[] bytes, string tableName)
    {
        var task = new Func<Task<DataTable>>(() => ToDataTableAsync(culture, bytes, tableName)).Run();
        WaiterContainer.Instance.Waiter.WaitForTask(task);
        return task.Result;
    }

    public static Task<DataTable> ToDataTableAsync(this CultureInfo culture, FileInfo filePath)
    {
        var memoryStream = new MemoryStream();
        filePath.CopyTo(memoryStream);
        memoryStream.Close();
        var readAllBytes = memoryStream.GetBuffer();
        return culture.ToDataTable(readAllBytes, Path.GetFileNameWithoutExtension(filePath.FullName)).FromResult()!;
    }

    public static Task<DataTable> ToDataTableAsync(this CultureInfo culture, byte[] bytes, string tableName)
    {
        var decoded = bt::System.EncodingDetector.Decode(bytes);
        var dataTable = culture.ToDataTable(decoded);
        dataTable.TableName = tableName;
        return dataTable.FromResult();
    }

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

        var strings = readLine?.Split(new[] { culture.TextInfo.ListSeparator }, StringSplitOptions.None);
        var cleanEscapedComma = strings != null
            ? culture.GetCommaHandler().CleanEscapedComma(strings.ToList())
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