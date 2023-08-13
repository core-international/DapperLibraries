using System;
using System.Data;

namespace DapperLibrary.BaseTypes;

public static class DataRowExtension
{
    public static string ToString(this DataRow dataRow, string columnName)
    {
        return DapperLibrary.DataRowExtension.ToString(dataRow, columnName);
    }

    public static bool IsNullOrEmpty(this DataRow dataRow, string columnName)
    {
        return DapperLibrary.DataRowExtension.IsNullOrEmpty(dataRow, columnName);
    }

    public static bool StartsWith(this DataRow dataRow, string columnName, string stringToSearch)
    {
        return DapperLibrary.DataRowExtension.StartsWith(dataRow, columnName, stringToSearch);
    }

    public static object? GetValue(this DataRow row, string columnName)
    {
        return row.Table.Columns.Contains(columnName) ? (row[columnName] == DBNull.Value ? null : row[columnName]) : null;
    }

    public static object? GetValue(this DataRow row, int index)
    {
        return row.Table.Columns.Count>index ? (row[index] == DBNull.Value ? null : row[index]) : null;
    }

    public static bool SetValue(this DataRow row, string columnName, object? value)
    {
        if(row.Table.Columns.Contains(columnName))
        {
            row[columnName] = (value==DBNull.Value ? null : value);
            return true;
        }

        return false;
    }

    public static bool SetValue(this DataRow row, int index, object? value)
    {
        if (row.Table.Columns.Count > index)
        {
            row[index] = value == DBNull.Value ? null : value;
            return true;
        }

        return false;
    }

    public static object[] GetOriginalItemArray(this DataRow row)
    {
        object[] objects = new object[row.Table.Columns.Count];
        for (var index = 0; index < objects.Length; index++)
        {
            objects[index] = row[index, DataRowVersion.Original];
        }

        return objects;
    }
}