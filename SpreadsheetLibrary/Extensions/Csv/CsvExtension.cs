using System.Data;
using System.Globalization;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Csv;
using SpreadsheetLibrary.Extensions.BaseTypes;

namespace SpreadsheetLibrary.Extensions.Csv;

/// <summary>
///     CsvExtension class.
/// </summary>
public static class CsvExtension
{
    /// <summary>
    ///     CSVs to data set.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns>DataSet.</returns>
    public static DataSet CsvToDataSet(this CultureInfo culture, string filePath)
    {
        var dataTable = culture.CsvToDataTable(filePath);
        var dataSet = new DataSet();
        dataSet.Tables.Clear();
        dataSet.Tables.Add(dataTable);
        return dataSet;
    }

    /// <summary>
    ///     CSVs to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="filePath">The file path.</param>
    /// <returns>DataTable.</returns>
    public static DataTable CsvToDataTable(this CultureInfo culture, string filePath)
    {
        var readAllBytes = File.ReadAllBytes(filePath);
        var readAllText = EncodingDetector.Decode(readAllBytes);
        var dataTable = CsvContentToDataTable(culture, readAllText);
        dataTable.TableName = Path.GetFileNameWithoutExtension(filePath);
        return dataTable;
    }

    /// <summary>
    /// Convert the string containing CSV to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="readAllText">The read all text.</param>
    /// <returns></returns>
    public static DataTable CsvContentToDataTable(this CultureInfo culture, string readAllText)
    {
        using var sr = new StringReader(readAllText);
        var dt = CsvToDataTable(culture, sr);
        return dt;
    }

    /// <summary>
    /// CSVs to data table.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <param name="sr">The sr.</param>
    /// <returns></returns>
    public static DataTable CsvToDataTable(this CultureInfo culture, TextReader? sr)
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

    /// <summary>
    ///     Converts to csv.
    /// </summary>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="filePath">The file path.</param>
    /// <param name="logger">The logger.</param>
    public static void ToCsv(this CultureInfo cultureInfo, DataTable dataTable, string filePath, ILogger logger)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var sw = new StreamWriter(filePath, false);
            ToCsv(cultureInfo, dataTable, sw);

            sw.Close();
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
        }
    }

    /// <summary>
    /// Converts to csv.
    /// </summary>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="sw">The sw.</param>
    public static void ToCsv(this CultureInfo cultureInfo, DataTable dataTable, TextWriter sw)
    {
        WriteColumnHeader(cultureInfo, dataTable, sw);
        foreach (DataRow dr in dataTable.Rows)
        {
            for (var i = 0; i < dataTable.Columns.Count; i++)
            {
                if (!Convert.IsDBNull(dr[i]))
                {
                    var value = Convert.ToString(dr[i], cultureInfo) ?? "";
                    if (value.Contains(cultureInfo.TextInfo.ListSeparator))
                    {
                        if (value.ToLower() == "true")
                        {
                            value = "1";
                        }
                        else if (value.ToLower() == "false")
                        {
                            value = "0";
                        }
                        else
                        {
                            value = $"\"{value}\"";
                        }

                        sw.Write(value.Trim());
                    }
                    else
                    {
                        sw.Write(value.Trim());
                    }
                }

                if (i < dataTable.Columns.Count - 1)
                {
                    sw.Write(cultureInfo.TextInfo.ListSeparator);
                }
            }

            sw.Write(sw.NewLine);
        }
    }

    public static void WriteColumnHeader(this CultureInfo cultureInfo, DataTable dataTable, TextWriter sw)
    {
        for (var i = 0; i < dataTable.Columns.Count; i++)
        {
            sw.Write(dataTable.Columns[i]);
            if (i < dataTable.Columns.Count - 1)
            {
                sw.Write(cultureInfo.TextInfo.ListSeparator);
            }
        }

        sw.Write(sw.NewLine);
    }
}