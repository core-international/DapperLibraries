
using System;

namespace DapperLibrary.Data.Helpers;

internal static class ToSelectAddingHelper
{
    public static string? GetToSelectAdding(string tableName, string beforeStart, string beforeEnd,
        string? select)
    {
        if (select != null)
        {
            select = select.ReplaceWith(" ", "\t", "\r", "\n");
            var indexOfWhere = select.IndexOf(" WHERE ", StringComparison.InvariantCultureIgnoreCase);
            var beforeEndWithTableName = string.Format(beforeEnd, tableName);
            var beforeStartWithTableName = string.Format(beforeStart, tableName);
            if (indexOfWhere < 0)
            {
                return $"{beforeStartWithTableName} {select} {beforeEndWithTableName}";
            }

            var substring = " AND " + select.Substring(indexOfWhere + 7);
            return
                $"{beforeStartWithTableName} {select.Substring(0, indexOfWhere)} {beforeEndWithTableName} {substring}";
        }

        return null;
    }
}