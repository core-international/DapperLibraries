using System;
using System.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DapperLibrary.BaseTypes;

public static class DataRowExtension
{
    public static string ToJson(this DataRow row, JsonSerializerSettings? settings = null, bool indented = false)
    {
        if (row == null)
            throw new ArgumentNullException(nameof(row));

        var obj = new JObject();

        foreach (DataColumn col in row.Table.Columns)
        {
            var value = row[col];
            obj[col.ColumnName] = value == DBNull.Value ? JValue.CreateNull() : JToken.FromObject(value);
        }

        return JsonConvert.SerializeObject(
            obj,
            indented ? Formatting.Indented : Formatting.None,
            settings ?? new JsonSerializerSettings()
        );
    }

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
        return row.Table.Columns.Count > index ? (row[index] == DBNull.Value ? null : row[index]) : null;
    }

    public static bool SetValue(this DataRow row, string columnName, object? value)
    {
        if (row.Table.Columns.Contains(columnName))
        {
            row[columnName] = (value == DBNull.Value ? null : value);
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

    public static object?[] GetRowValues(this DataRow dataRow, string[] columnNames)
    {
        return GetRowValues(dataRow, columnNames, new object[columnNames.Length]);
    }

    internal static object?[] GetRowValues(this DataRow dataRow, string[] columnNames, object?[] values)
    {
        for (var i = 0; i < columnNames.Length; i++)
        {
            var columnName = columnNames[i];
            values[i] = dataRow[columnName] == DBNull.Value ? null : dataRow[columnName];
        }

        return values;
    }

    public static bool RowsAreEqual(this DataRow row1, DataRow row2)
    {
        if (row1 == null || row2 == null)
            return false;

        if (row1.Table.Columns.Count != row2.Table.Columns.Count)
            return false;

        foreach (DataColumn column in row1.Table.Columns)
        {
            var value1 = row1[column];
            var value2 = row2.Table.Columns.Contains(column.ColumnName)
                ? row2[column.ColumnName]
                : null;

            // Handle DBNulls properly
            if (value1 == DBNull.Value && value2 == DBNull.Value)
                continue;
            if (value1 == DBNull.Value || value2 == DBNull.Value)
                return false;

            if (!Equals(value1, value2))
                return false;
        }

        return true;
    }

}