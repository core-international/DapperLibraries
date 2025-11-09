using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace DapperLibrary.DbContexts;

public static class RawCommandTextExtension
{
    public static string GetValues(this DataTable dataTable, DataRow row)
    {
        if (dataTable.Columns.Cast<DataColumn>().All(c => string.IsNullOrEmpty(row[c].ToString())))
        {
            return "";
        }

        return string
            .Join(", ", dataTable.Columns.Cast<DataColumn>().Select(c => $"'{GetValue(row, c.ColumnName)}'").ToArray())
            .Replace("\r\n", " ").Replace("\r", " ").Replace("\n", " ").Replace("'0'", "0").Replace("'1'", "1");
    }

    internal static string GetValue(DataRow row, string columnName)
    {
        var value = row[columnName];

        if (value == DBNull.Value)
        {
            return string.Empty;
        }

        if (value is DateTime)
        {
            var dt = Convert.ToDateTime(value);
            return dt.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

        if (DateTime.TryParse(value?.ToString() ?? string.Empty, out var d))
        {
            return d.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

        bool b;
        if (value is bool)
        {
            b = Convert.ToBoolean(value);
            return b ? "1" : "0";
        }

        if (bool.TryParse(value?.ToString() ?? string.Empty, out b))
        {
            return b ? "1" : "0";
        }

        decimal dec;
        if (value is decimal)
        {
            dec = Convert.ToDecimal(value);
            return Convert.ToString(dec, CultureInfo.InvariantCulture);
        }

        if (decimal.TryParse(value?.ToString() ?? string.Empty, out dec))
        {
            return Convert.ToString(dec, CultureInfo.InvariantCulture);
        }

        // Fallback for all other types
        var s = Convert.ToString(value, CultureInfo.InvariantCulture)?.Replace("'", "''") ?? string.Empty;
        return s;
    }
}