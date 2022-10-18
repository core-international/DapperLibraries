using System.Collections.Generic;
using System.Data;

namespace DapperLibrary.Extensions.BaseTypes;

/// <summary>
///     ListExtensions class.
/// </summary>
public static class ListExtensions
{
    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="list">The list.</param>
    /// <param name="columnName">Name of the column.</param>
    /// <returns></returns>
    public static DataTable ToDataTable(this List<string> list, string columnName)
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
}