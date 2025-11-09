using System.Collections.Generic;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class ToDictionariesExtension
{
    public static IEnumerable<Map<string, object?>> ToDictionaries(this IDataReader reader)
    {
        while (reader.Read())
        {
            var dictionary = new Map<string, object?>();
            for (var i = 0; i < reader.FieldCount; i++)
            {
                var columnName = reader.GetName(i);
                dictionary.Add(columnName, reader[columnName] == DBNull.Value ? null : reader[columnName]);
            }

            yield return dictionary;
        }

        reader.Close();
    }

    public static IEnumerable<Map<string, object?>> ToDictionaries(this DataTable table)
    {
        foreach (DataRow tableRow in table.Rows)
        {
            yield return tableRow.ToDictionary();
        }
    }

    public static Map<string, object?> ToDictionary(this DataRow row)
    {
        var dictionary = new Map<string, object?>();
        foreach (DataColumn tableColumn in row.Table.Columns)
        {
            dictionary.Add(tableColumn.ColumnName,
                row[tableColumn.ColumnName] == DBNull.Value ? null : row[tableColumn.ColumnName]);
        }

        return dictionary;
    }
}