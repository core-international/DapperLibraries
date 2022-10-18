using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace DapperLibrary.Extensions.BaseTypes;

/// <summary>
///     DataTableExtensions class.
/// </summary>
public static class DataTableExtensions
{
    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="data">The data.</param>
    /// <returns></returns>
    public static DataTable ToDataTable<T>(this IEnumerable<T> data)
    {
        var properties =
            TypeDescriptor.GetProperties(typeof(T));
        var table = new DataTable();
        foreach (PropertyDescriptor prop in properties)
        {
            table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
        }

        foreach (var item in data)
        {
            var row = table.NewRow();
            foreach (PropertyDescriptor prop in properties)
            {
                if (item != null)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
            }

            table.Rows.Add(row);
        }

        return table;
    }
}