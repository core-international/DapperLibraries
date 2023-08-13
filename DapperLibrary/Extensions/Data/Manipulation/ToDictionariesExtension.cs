using System;
using System.Collections.Generic;
using System.Data;

namespace DapperLibrary.Data.Manipulation;

public static class ToDictionariesExtension
{
    public static IEnumerable<Map<string, object?>> ToDictionaries(this IDataReader reader)
    {
        while (reader.Read())
        {
            var dictionary = new Map<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                var columnName = reader.GetName(i);
                dictionary.Add(columnName, reader[columnName] == DBNull.Value ? null : reader[columnName]);
            }
            yield return dictionary;
        }
        reader.Close();
    }

    public static IEnumerable<Map<string, object?>> ToDictionaries(this DataTable? table)
    {
        foreach (DataRow tableRow in table.Rows)
        {
            yield return tableRow.ToDictionary();
        }
    }

}