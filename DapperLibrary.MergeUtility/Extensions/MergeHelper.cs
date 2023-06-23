using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using MergeHelperInternal = DapperLibrary.Internals.Merge.MergeHelperInternal;

namespace DapperLibrary;

public static class MergeHelper
{
    public static int MergeDataTable(this DapperContext instance, DataTable dataTable,
        params string[] primaryKeys)
    {
        return MergeDataTable(instance, dataTable, false, primaryKeys);
    }

    public static int MergeDataTable(this DapperContext instance, DataTable dataTable, bool deleteNonExisting, params string[] primaryKeys)
    {
        dataTable.PrimaryKey = primaryKeys.Select(n => dataTable.Columns[n]).ToArray();
        instance.CreateDataTableIfNotExists(dataTable);
        var mergeHelperInstance = CreateMergeHelper(instance, dataTable);
        ((MergeHelperInternal)mergeHelperInstance).DeleteNotExisting = deleteNonExisting;
        return mergeHelperInstance.Merge();
    }


    public static IMergeHelper CreateMergeHelper(this DapperContext database, DataTable dataTable)
    {
        return new MergeHelperInternal(database, dataTable);
    }

    public static IMergeHelper CreateMergeHelper(this DapperContext database,
        KeyValuePair<string, object>[][] keyValuePairs,
        string tableName)
    {
        return new MergeHelperInternal(database, keyValuePairs, tableName);
    }

    public static IMergeHelper CreateMergeHelper(this DapperContext database,
        DbDataReader dataReader, string tableName)
    {
        return new MergeHelperInternal(database, dataReader, tableName);
    }
}