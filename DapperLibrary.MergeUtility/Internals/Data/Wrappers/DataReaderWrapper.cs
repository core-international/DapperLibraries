#if NET461
extern alias ms;

using DataTableReader = ms::System.Data.DataTableReader;
using DataTable = ms::System.Data.DataTable;
using DbDataReader = ms::System.Data.Common.DbDataReader;
#else
using System.Data;
using System.Data.Common;
#endif
using DapperLibrary.Data.Wrappers.Base;

namespace DapperLibrary.Data.Wrappers;

public class DataReaderWrapper : WrapperBase
{
    private DataTable? _dataTable;

    public DataReaderWrapper(DbDataReader dataReader, string? tableName)
    {
        _dataTable = InitTable(dataReader, tableName);
    }

    public override DataTable? DataTable
    {
        get => _dataTable;
        protected set => _dataTable = value;
    }

    public override string? TableName { get; protected set; }

    public static implicit operator DataTable?(DataReaderWrapper dataReaderWrapper)
    {
        return dataReaderWrapper.DataTable;
    }

    public static implicit operator DbDataReader(DataReaderWrapper dataReaderWrapper)
    {
        return new DataTableReader(dataReaderWrapper.DataTable??new DataTable());
    }

    private DataTable InitTable(DbDataReader dbDataReader, string? tableName)
    {
        TableName = tableName;
        var dataTable = new DataTable()
        {
            TableName = tableName
        };
        dataTable.Load(dbDataReader);
        return dataTable;
    }
}