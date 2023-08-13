using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DapperLibrary.Data.Manipulation;

public static class DataRowExtension
{
    public static T? GetValue<T>(this DataRow row, string columnName)
    {
        return (T?)(!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value ? null : row[columnName]);
    }

    public static Map<string, object?> ToDictionary(this DataRow row)
    {
        var dictionary = new Map<string, object?>();
        foreach (var dataColumn in row.Table.Columns.Cast<DataColumn>())
        {
            var columnName = dataColumn.ColumnName;
            dictionary.Add(columnName, row[columnName] == DBNull.Value ? null : row[columnName]);
        }
        return dictionary;
    }
}