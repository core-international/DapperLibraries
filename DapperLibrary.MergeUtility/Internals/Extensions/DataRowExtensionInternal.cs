#if NET461
extern alias ms;
using Data_DataRow = ms::System.Data.DataRow;
using Data_DataTable = ms::System.Data.DataTable;
#else
using Data_DataRow = System.Data.DataRow;
using Data_DataTable = System.Data.DataTable;
#endif
using System;
using CoreLibrary.Collections;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions;

internal static class DataRowExtensionInternal
{
    extension(Data_DataRow row)
    {
        public DataTableItem GetItem()
        {
            return new DataTableItem(row);
        }

        public object? GetItem(string columnName)
        {
            return new DataTableItem(row)[columnName];
        }
    }

    public static DataTableItem GetRows(this Data_DataTable table, int i)
    {
        return new DataTableItem(table.Rows[i]);
    }

    public static IInstanceDictionary<string, object>? ToInstanceDictionary(this Data_DataRow r)
    {
        return r.GetDataRowValues(StringComparer.InvariantCultureIgnoreCase);
    }

}