using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Merge;

namespace DapperLibrary.Extensions.Data.Context;

public static class MergeHelper
{
    public static int MergeDataTable(this DapperContext database, DataTable dataTable, params string[] primaryKeys)
    {
        return new MergeHelperInternal(database, dataTable).MergeDataTable(primaryKeys);
    }

    public static int MergeDataTable(this DapperContext database, KeyValuePair<string, object?>[][] keyValues,
        string tableName, params string[] primaryKeys)
    {
        return new MergeHelperInternal(database, keyValues, tableName).MergeDataTable(primaryKeys);
    }

    public static int MergeDataTable(DapperContext database, DbDataReader dataReader, string tableName,
        params string[] primaryKeys)
    {
        return new MergeHelperInternal(database, dataReader, tableName).MergeDataTable(primaryKeys);
    }
}