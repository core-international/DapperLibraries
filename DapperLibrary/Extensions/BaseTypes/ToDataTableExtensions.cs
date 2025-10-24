using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DapperLibrary.Attributes;

namespace DapperLibrary.BaseTypes;

public static class ToDataTableExtensions
{

    public static DataTable ToDataTableAndSetTableName<T>(this IEnumerable<T> values, string? tableName)
    {
        var updated = values.ToDataTable();
        if (updated == null)
        {
            throw new InvalidOperationException(nameof(updated) + " != null");
        }
        updated.TableName = tableName;
        return updated;
    }

    public static DataTable ToDataTable(this IEnumerable<string> list, string columnName)
    {
        var dataTable = new DataTable();
        dataTable.Columns.Add(columnName);
        foreach (var s in list)
        {
            var row = dataTable.NewRow();
            row[0] = s;
            dataTable.Rows.Add(row);
        }

        return dataTable;
    }

    public static DataTable ToDataTable<T>(this IEnumerable<T> items)
    {
        return items.ToDataTable(string.Empty);
    }

    public static DataTable ToDataTable<T>(this IEnumerable<T> items, string? tableName)
    {
        var dataTable = new DataTable(typeof(T).Name);
        var tableNameAttribute = (TableNameAttribute?)typeof(T).GetCustomAttributes(typeof(TableNameAttribute),
            inherit: true)?.FirstOrDefault();
        if (!string.IsNullOrEmpty(tableNameAttribute?.Name) && string.IsNullOrEmpty(tableName))
        {
            tableName = tableNameAttribute?.Name;
        }
        if (!string.IsNullOrEmpty(tableName))
        {
            dataTable.TableName = tableName;
        }
        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var primaryKeys = new Dictionary<int, string>();
        foreach (var propertyInfo in props)
        {
            var propertyType = propertyInfo.PropertyType;
            if (propertyType.IsGenericType)
            {
                propertyType = propertyType.GetGenericArguments()[0];
            }

            var columnName = propertyInfo.Name;
            var columnNameAttribute = (ColumnNameAttribute?)propertyInfo.GetCustomAttributes(typeof(ColumnNameAttribute),
                inherit: true)?.FirstOrDefault();
            var name = columnNameAttribute?.Name;
            if (!string.IsNullOrEmpty(name))
            {
                columnName = name;
            }
            dataTable.Columns.Add(columnName, propertyType);
            var primaryKeyAttribute = (PrimaryKeyAttribute?)propertyInfo.GetCustomAttributes(typeof(PrimaryKeyAttribute),
                inherit: true)?.FirstOrDefault();
            if (primaryKeyAttribute != null)
            {
                primaryKeys.Add(primaryKeyAttribute.Index, columnName!);
            }
        }

        if (primaryKeys.Count > 0)
        {
            SetTablePrimaryKeys(primaryKeys, dataTable);
        }

        foreach (var item in items)
        {
            var values = new object[props.Length];
            for (var i = 0; i < props.Length; i++)
            {
                if (!props[i].CanRead || props[i].GetGetMethod().GetParameters().Length > 0)
                {
                    continue;
                }
                values[i] = props[i].GetValue(item, null);
            }
            dataTable.Rows.Add(values);
        }
        return dataTable;
    }

    private static void SetTablePrimaryKeys(Dictionary<int, string> primaryKeys, DataTable dataTable)
    {
        var primaryKeysCount = primaryKeys.Count;
        var tablePrimaryKeys = new DataColumn[primaryKeysCount];
        int ix = 0;
        foreach (var index in primaryKeys.Keys.OrderBy(k => k))
        {
            tablePrimaryKeys[ix] = dataTable.Columns[primaryKeys[index]];
        }
        dataTable.PrimaryKey = tablePrimaryKeys;
    }
}