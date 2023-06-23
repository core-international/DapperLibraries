using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Data.Wrappers;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Internals.Merge;

internal partial class MergeHelperInternal
{
    public MergeHelperInternal(DapperContext database, DbDataReader dataReader, string tableName) : this(
        (DapperContext) database,
        new DataReaderWrapper(dataReader, tableName).DataTable)
    {
    }

    public DataTable GetDiffsTable(DbDataReader dataReader, string[] primaryKeys,
        out int modifiedRows)
    {
        return GetDiffsTable(dataReader.ToDataTable(TableName, true), primaryKeys, out modifiedRows);
    }
}