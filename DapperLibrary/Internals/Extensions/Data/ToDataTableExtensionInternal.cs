using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using DapperLibrary.Attributes;

namespace DapperLibrary;

internal static class ToDataTableExtensionInternal
{

    extension(IEnumerable<string> enumerable)
    {
        public DataTable ToDataTableAddingColumns(params string[] columnNames)
        {
            return enumerable.ToDataTableWithNameAddingColumns(null, columnNames);
        }

        public DataTable ToDataTableWithNameAddingColumns(string? tableName, params string[] columnNames)
        {
            var dataTable = new DataTable();
            if (!string.IsNullOrEmpty(tableName))
            {
                dataTable.TableName = tableName;
            }

            foreach (var columnName in columnNames)
            {
                dataTable.Columns.Add(columnName);
            }
            foreach (var s in enumerable)
            {
                var row = dataTable.NewRow();
                row[0] = s;
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }
    }

    extension<T>(IEnumerable<T> items)
    {
        public DataTable ToDataTable()
        {
            return items.ToDataTable(string.Empty);
        }

        public DataTable ToDataTable(string? tableName)
        {
            var dataTable = new DataTable(typeof(T).Name);
            var tableNameAttribute = (TableNameAttribute?)typeof(T).GetCustomAttributes(
                typeof(TableNameAttribute), true)?.FirstOrDefault();
            if (!string.IsNullOrEmpty(tableNameAttribute?.Name) && string.IsNullOrEmpty(tableName))
            {
                tableName = tableNameAttribute?.Name;
            }
            if (!string.IsNullOrEmpty(tableName))
            {
                dataTable.TableName = tableName;
            }
            var props = typeof(T).GetProperties(BindingFlags.Public | 
                                                BindingFlags.Instance);
            var primaryKeys = new Dictionary<int, string>();
            foreach (var propertyInfo in props)
            {
                var propertyType = propertyInfo.PropertyType;
                if (propertyType.IsGenericType)
                {
                    propertyType = propertyType.GetGenericArguments()[0];
                }

                var columnName = propertyInfo.Name;
                var columnNameAttribute = (ColumnNameAttribute?)propertyInfo.GetCustomAttributes(
                    typeof(ColumnNameAttribute), true)?.FirstOrDefault();
                var name = columnNameAttribute?.Name;
                if (!string.IsNullOrEmpty(name))
                {
                    columnName = name;
                }
                dataTable.Columns.Add(columnName, propertyType);
                var primaryKeyAttribute = (PrimaryKeyAttribute?)propertyInfo.GetCustomAttributes(
                    typeof(PrimaryKeyAttribute), true)?.FirstOrDefault();
                if (primaryKeyAttribute != null)
                {
                    primaryKeys.Add(primaryKeyAttribute.Index, columnName);
                }
                var timestampAttribute = (TimestampAttribute?)propertyInfo.GetCustomAttributes(
                    typeof(TimestampAttribute), true)?.FirstOrDefault();
                if (timestampAttribute != null)
                {
                    primaryKeys.Add(primaryKeys.Keys.Count > 0 ? primaryKeys.Keys.Max() : -1 + 1, columnName);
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
    }

    private static void SetTablePrimaryKeys(Dictionary<int, string> primaryKeys, DataTable dataTable)
    {
        var primaryKeysCount = primaryKeys.Count;
        var tablePrimaryKeys = new DataColumn[primaryKeysCount];
        var ix = 0;
        foreach (var index in primaryKeys.Keys.OrderBy(k => k))
        {
            tablePrimaryKeys[ix] = dataTable.Columns[primaryKeys[index]];
        }
        dataTable.PrimaryKey = tablePrimaryKeys;
    }
}