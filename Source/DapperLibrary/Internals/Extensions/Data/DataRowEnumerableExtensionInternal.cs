using System.Collections.Generic;
using System.Data;

namespace DapperLibrary;

internal static class DataRowEnumerableExtensionInternal
{
    public static DataTable CopyToDataTableWithName(this IEnumerable<DataRow> dataRows, string tableName)
    {
        var dataTable = dataRows.CopyToDataTable();
        dataTable.TableName = tableName;
        return dataTable;
    }

}