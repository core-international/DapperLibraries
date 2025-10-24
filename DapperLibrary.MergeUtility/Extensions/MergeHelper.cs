#if NET461
extern alias ms;
using DbDataReader = ms::System.Data.Common.DbDataReader;
using DataTable = ms::System.Data.DataTable;
#else
using DbDataReader = System.Data.Common.DbDataReader;
using DataTable = System.Data.DataTable;
#endif
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using MergeHelperInternal = DapperLibrary.Merge.MergeHelperInternal;

namespace DapperLibrary;

public static class MergeHelper
{
    public static int MergeDataTable(this IDapperContext instance, DataTable? dataTable,
        params string[] primaryKeys)
    {
        return MergeDataTable(instance, dataTable, false, primaryKeys);
    }

    public static int MergeDataTable(this IDapperContext instance, DataTable? dataTable, bool deleteNonExisting, params string[] primaryKeys)
    {
        if (dataTable != null)
        {
            dataTable.PrimaryKey = primaryKeys.Select(n => dataTable.Columns[n]).ToArray();
            instance.CreateDataTableIfNotExists(dataTable);
            var mergeHelperInstance = CreateMergeHelper(instance, dataTable);
            ((MergeHelperInternal)mergeHelperInstance).DeleteNotExisting = deleteNonExisting;
            return mergeHelperInstance.Merge();
        }

        return 0;
    }


    public static IMergeHelper CreateMergeHelper(this IDapperContext database, DataTable? dataTable)
    {
        return new MergeHelperInternal(database, dataTable);
    }

    public static IMergeHelper CreateMergeHelper(this IDapperContext database,
        KeyValuePair<string, object>[][] keyValuePairs,
        string? tableName)
    {
        return new MergeHelperInternal(database, keyValuePairs, tableName);
    }

    public static IMergeHelper CreateMergeHelper(this IDapperContext database,
        DbDataReader dataReader, string? tableName)
    {
        return new MergeHelperInternal(database, dataReader, tableName);
    }
}