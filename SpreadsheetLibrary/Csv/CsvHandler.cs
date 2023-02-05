using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SpreadsheetLibrary.Internals.Extensions.Csv;

namespace SpreadsheetLibrary.Csv
{
    public static class CsvHandler
    {
        /// <summary>
        ///     Convert the string containing CSV to data table.
        /// </summary>
        /// <param name="culture">The culture.</param>
        /// <param name="csvContent">The CSV content.</param>
        /// <returns></returns>
        public static DataTable ToDataTable(CultureInfo culture, string csvContent)
        {
            using var sr = new StringReader(csvContent);
            var dt = culture.ToDataTable(sr);
            return dt;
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
    }
}
