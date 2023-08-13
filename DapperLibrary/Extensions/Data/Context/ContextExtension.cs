using System;
using System.Globalization;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class ContextExtension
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
            placeHolder = $"'{offset}'";
        }
        else if (value is DateTime)
        {
            placeHolder = database.DatabaseModel.FormatDatetimeAsString?.Invoke((DateTime)value) ?? $"'{value.ToString(CultureInfo.InvariantCulture)}'";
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

}