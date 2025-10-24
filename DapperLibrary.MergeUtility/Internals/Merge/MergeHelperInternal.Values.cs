#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using System.Collections.Generic;
using DapperLibrary.BaseTypes;
using DapperLibrary.Data.Wrappers;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Merge;

internal partial class MergeHelperInternal
{
    public MergeHelperInternal(IDapperContext database, KeyValuePair<string, object>[][] keyValuePairs,
        string? tableName) : this(
        database, new KeyValuePairsWrapper(keyValuePairs, tableName).DataTable)
    {
    }

    public DataTable? GetDiffsTable(KeyValuePair<string, object>[][] oldkeyValuePairs, string[] primaryKeys,
        out int modifiedRows)
    {
        return GetDiffsTable(oldkeyValuePairs.ToDataTable(TableName), primaryKeys, out modifiedRows);
    }
}