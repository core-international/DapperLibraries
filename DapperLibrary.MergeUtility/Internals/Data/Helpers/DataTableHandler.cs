#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using CoreLibrary.Collections;

namespace DapperLibrary.Data.Helpers;

internal static class DataTableHandler
{
    public static IEnumerable<DataRow> GetDataRows(DataTable? dataTable)
    {
        return dataTable?.Rows.Cast<DataRow>() ?? new DataRow[0];
    }

    public static IEnumerable<IInstanceDictionary<string, object>?> GetDataRowValues(DataTable dataTable,
        StringComparer stringComparer)
    {
        return GetDataRows(dataTable).Select(r => GetDataRowValues(r, stringComparer));
    }

    public static IInstanceDictionary<string, object>? GetDataRowValues(DataRow? dataRow,
        StringComparer stringComparer)
    {
        if (dataRow == null)
        {
            return null;
        }

        var instanceDictionary =
            DataRowExtensionInstanceDictionaryHelper.Instance.GetDataRowExtensionInstanceDictionary;
        if (instanceDictionary == null)
        {
            instanceDictionary = InstanceDictionary<string, string[]>.CreateDictionary();
            DataRowExtensionInstanceDictionaryHelper.Instance.GetDataRowExtensionInstanceDictionary =
                instanceDictionary;
        }

        var @in = string.Join(", ", dataRow.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName)
#if NET35
                .ToArray()
#endif
        );
        var tableTableName =
            $"{dataRow.Table.TableName}{@in}";

        var array = instanceDictionary[tableTableName];
        if (array == null)
        {
            array = dataRow.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
            instanceDictionary[tableTableName] = array;
        }

        var dictionary = InstanceDictionary<string, object>.CreateDictionary(stringComparer);
        foreach (var dataColumn in array)
        {
            dictionary[dataColumn] = dataRow[dataColumn];
        }

        return dictionary;
    }

    public static IInstanceDictionary<string, object>?[] GetDataRowValuesAsDictionaryArray(DataTable dataTable)
    {
        return GetDataRowValues(dataTable, StringComparer.InvariantCultureIgnoreCase).ToArray();
    }
}