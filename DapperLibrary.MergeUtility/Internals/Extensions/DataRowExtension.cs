#if NET461
extern alias ms;

using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using System.Data;
#endif
using System;
using CoreLibrary.Collections;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions;

internal static class DataRowExtension
{
    public static DataTableItem GetItem(this DataRow row)
    {
        return new DataTableItem(row);
    }

    public static object? GetItem(this DataRow row, string columnName)
    {
        return new DataTableItem(row)[columnName];
    }

    public static DataTableItem GetRows(this DataTable table, int i)
    {
        return new DataTableItem(table.Rows[i]);
    }

    public static IInstanceDictionary<string, object>? ToInstanceDictionary(this DataRow r)
    {
        return r.GetDataRowValues(StringComparer.InvariantCultureIgnoreCase);
    }

}