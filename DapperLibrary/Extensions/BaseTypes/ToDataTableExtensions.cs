using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace DapperLibrary.Extensions.BaseTypes;

public static class ToDataTableExtensions
{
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

    public static DataTable ToDataTable<T>(this IEnumerable<T> items, string tableName)
    {
        DataTable dataTable = new DataTable(typeof(T).Name);
        if (!string.IsNullOrEmpty(tableName))
        {
            dataTable.TableName = tableName;
        }
        PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (PropertyInfo prop in props)
        {
            var propertyType = prop.PropertyType;
            if (propertyType.IsGenericType)
            {
                propertyType = propertyType.GetGenericArguments()[0];
            }
            dataTable.Columns.Add(prop.Name, propertyType);
        }
        foreach (T item in items)
        {
            var values = new object[props.Length];
            for (int i = 0; i < props.Length; i++)
            {
                values[i] = props[i].GetValue(item, null);
            }
            dataTable.Rows.Add(values);
        }
        return dataTable;
    }
}