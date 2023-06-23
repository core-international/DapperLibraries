using System;
using System.Data;
using CoreLibrary.Interfaces.Collections;
using CoreLibrary.Utility.Conversion;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Extensions;

internal static class DataRowExtension
{
    public static DataTableItem GetItem(this DataRow row)
    {
        return new DataTableItem(row);
    }

    public static object GetItem(this DataRow row, string columnName)
    {
        return new DataTableItem(row)[columnName];
    }

    public static DataTableItem GetRows(this DataTable table, int i)
    {
        return new DataTableItem(table.Rows[i]);
    }

    public static IInstanceDictionary<string, object> ToInstanceDictionary(this DataRow r)
    {
        return r.GetDataRowValues(StringComparer.InvariantCultureIgnoreCase);
    }

    public static T Value<T>(this DataRow row, string columnName)
    {
        return DbConvertUtility.Instance.ConvertTo<T>(row.GetItem(columnName), false, false);
    }
}