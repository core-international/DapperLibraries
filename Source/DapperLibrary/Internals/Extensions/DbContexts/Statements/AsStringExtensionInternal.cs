using System;
using System.Globalization;

namespace DapperLibrary.DbContexts;

internal static class AsStringExtensionInternal
{
    public static string ValueAsString(this IDapperContext database, object? value)
    {
        string? placeHolder;
        if (value == null || value == DBNull.Value)
        {
            placeHolder = "NULL";
        }
        else if (value is DateTimeOffset offset)
        {
            placeHolder = FormatDateTimeOffset(offset);
        }
        else if (value is DateTime)
        {
            placeHolder = database.DatabaseModel.FormatDatetimeAsString?.Invoke((DateTime)value) ?? 
                          $"'{value.ToString(CultureInfo.InvariantCulture)}'";
        }
        else if (value is bool b)
        {
            placeHolder = $"{(b ? 1 : 0)}";
        }
        else if (value is string s)
        {
            placeHolder = $"'{s.Replace("'", "''")}'";
        }
        else
        {
            placeHolder = Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        return placeHolder??string.Empty;
    }

    // ISO 8601: a culture-dependent literal lets the server swap day and month.
    public static string FormatDateTimeOffset(DateTimeOffset value)
    {
        return $"'{value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture)}'";
    }

    // Style 126 (ISO 8601) reads the same whatever the language of the login.
    public static string FormatSqlServerDatetime(DateTime value)
    {
        return $"CONVERT(datetime, '{value.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture)}', 126)";
    }
}