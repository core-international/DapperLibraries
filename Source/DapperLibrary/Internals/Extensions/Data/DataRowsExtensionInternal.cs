using System.Collections.Generic;
using System.Data;

namespace DapperLibrary;

internal static class DataRowsExtensionInternal
{
    public static DataTable CopyToDataTable(this IEnumerable<DataRow> sortedRows, string tableName)
    {
        var copyToDataTable = sortedRows.CopyToDataTable();
        copyToDataTable.TableName = tableName;
        if (string.IsNullOrEmpty(copyToDataTable.TableName))
        {
            copyToDataTable.TableName = "DataTable";
        }
        return copyToDataTable;
    }
}