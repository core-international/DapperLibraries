using System.Collections.Generic;
using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Internals.Data.Wrappers;

namespace DapperLibrary.Internals.Merge;

internal partial class MergeHelperInternal
{
    public MergeHelperInternal(DapperContext database, KeyValuePair<string, object>[][] keyValuePairs,
        string tableName) : this(
        (DapperContext) database, new KeyValuePairsWrapper(keyValuePairs, tableName).DataTable)
    {
    }

    public DataTable GetDiffsTable(KeyValuePair<string, object>[][] oldkeyValuePairs, string[] primaryKeys,
        out int modifiedRows)
    {
        return GetDiffsTable(oldkeyValuePairs.ToDataTable(TableName), primaryKeys, out modifiedRows);
    }
}