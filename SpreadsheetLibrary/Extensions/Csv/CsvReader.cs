using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using SpreadsheetLibrary.BaseTypes;
using SpreadsheetLibrary.Extensions.Csv;

namespace SpreadsheetLibrary.Csv;

public static class CsvHandler
{
    extension(CultureInfo culture)
    {
        public ICommaHandler GetCommaHandler()
        {
            return new CommaHandler(culture);
        }

        public DataTable ToDataTable(string csvContent)
        {
            using var sr = new StringReader(csvContent);
            var dt = culture.ToDataTable(sr);
            return dt;
        }
    }

    public static DataTable ToDataTable(this CultureInfo? culture, TextReader? reader)
    {
        culture ??= CultureInfo.CurrentCulture;
        var table = new DataTable();
        if (reader == null)
        {
            return table;
        }

        var headers = CsvExtension.GetCleanedValues(culture, reader);
        if (headers == null || headers.Count == 0)
        {
            return table;
        }

        foreach (var header in headers)
        {
            table.Columns.Add(header);
        }

        while (CsvExtension.GetCleanedValues(culture, reader) is { } line)
        {
            if (line.Count == 0)
            {
                break;
            }
            if (line.All(item => string.IsNullOrEmpty(item?.Replace("\0", string.Empty))))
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
}