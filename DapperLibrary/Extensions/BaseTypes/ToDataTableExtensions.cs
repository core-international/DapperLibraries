using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace DapperLibrary.Extensions.BaseTypes;

/// <summary>
///     ListExtensions class.
/// </summary>
public static class ToDataTableExtensions
{
    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="list">The list.</param>
    /// <param name="columnName">Name of the column.</param>
    /// <returns></returns>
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

    /// <summary>
    /// Converts to data table.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="items">The items.</param>
    /// <returns></returns>
    public static DataTable ToDataTable<T>(this IEnumerable<T> items)
    {
        return items.ToDataTable(string.Empty);
    }

    /// <summary>
    /// Converts to data table.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="items">The items.</param>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public static DataTable ToDataTable<T>(this IEnumerable<T> items, string tableName)
    {
        DataTable dataTable = new DataTable(typeof(T).Name);
        if (!string.IsNullOrEmpty(tableName))
        {
            dataTable.TableName = tableName;
        }
        //Get all the properties
        PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (PropertyInfo prop in props)
        {
            //Setting column names as Property names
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
                //inserting property values to data table rows
                values[i] = props[i].GetValue(item, null);
            }
            dataTable.Rows.Add(values);
        }
        //put a breakpoint here and check data table
        return dataTable;
    }
}