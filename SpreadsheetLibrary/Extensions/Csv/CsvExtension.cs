using System.Data;
using System.Globalization;
using Microsoft.Extensions.Logging;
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
        var dt = new DataTable();
        using var sr = new StreamReader(filePath);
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

        while (!sr.EndOfStream)
        {
            var line = sr.ReadLine();
            var values = line?.Split(new[] { culture.TextInfo.ListSeparator }, StringSplitOptions.None).ToList() ??
                         new List<string>();
            values.CleanEscapedComma();
            var dr = dt.NewRow();
            for (var i = 0; i < Math.Min(headers.Count, values.Count); i++)
            {
                dr[i] = values[i];
            }

            dt.Rows.Add(dr);
        }

        dt.TableName = Path.GetFileNameWithoutExtension(filePath);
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
            for (var i = 0; i < dataTable.Columns.Count; i++)
            {
                sw.Write(dataTable.Columns[i]);
                if (i < dataTable.Columns.Count - 1)
                {
                    sw.Write(cultureInfo.TextInfo.ListSeparator);
                }
            }

            sw.Write(sw.NewLine);
            foreach (DataRow dr in dataTable.Rows)
            {
                for (var i = 0; i < dataTable.Columns.Count; i++)
                {
                    if (!Convert.IsDBNull(dr[i]))
                    {
                        var value = dr[i].ToString()!;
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

                            sw.Write(value);
                        }
                        else
                        {
                            sw.Write(dr[i].ToString());
                        }
                    }

                    if (i < dataTable.Columns.Count - 1)
                    {
                        sw.Write(cultureInfo.TextInfo.ListSeparator);
                    }
                }

                sw.Write(sw.NewLine);
            }

            sw.Close();
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
        }
    }
}