
using System;

namespace DapperLibrary.Internals.Data.Helpers;

internal static class TableNameHelper
{
    public static string GetToSelectAdding(string tableName, string beforeStart, string beforeEnd,
        string select)
    {
        if (select != null)
        {
            var indexOf = select.IndexOf(" WHERE ", StringComparison.Ordinal);
            var format = string.Format(beforeEnd, tableName);
            if (indexOf < 0)
            {
                return string.Format(beforeStart, tableName) + select + $" {format}";
            }

            var substring = format.Contains(" WHERE ")
                ? " AND " + select.Substring(indexOf + 7)
                : select.Substring(indexOf);
            return string.Format(beforeStart, tableName) + select.Substring(0, indexOf) +
                   $" {format} {substring}";
        }

        return null;
    }
}