#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
using DbDataReader = ms::System.Data.Common.DbDataReader;
#else
using System.Data;
using System.Data.Common;
#endif
using DapperLibrary.Data.Wrappers;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;

namespace DapperLibrary.Merge;

internal partial class MergeHelperInternal
{
    public MergeHelperInternal(IDapperContext database, DbDataReader dataReader, string? tableName) : this(
        database, new DataReaderWrapper(dataReader, tableName).DataTable)
    {
    }

    public DataTable? GetDiffsTable(DbDataReader dataReader, string[] primaryKeys,
        out int modifiedRows)
    {
        return GetDiffsTable(dataReader.ToDataTable(TableName, true), primaryKeys, out modifiedRows);
    }
}