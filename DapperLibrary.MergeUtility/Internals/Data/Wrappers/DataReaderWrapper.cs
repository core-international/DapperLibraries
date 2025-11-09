#if NET461
extern alias ms;
using DbDataReader = ms::System.Data.Common.DbDataReader;
using DataTable = ms::System.Data.DataTable;
using DataTableReader = ms::System.Data.DataTableReader;
#else
using DbDataReader = System.Data.Common.DbDataReader;
using DataTable = System.Data.DataTable;
using DataTableReader = System.Data.DataTableReader;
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
        protected internal set => _dataTable = value;
    }

    public override string? TableName { get; protected internal set; }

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
        var dataTable = new DataTable
        {
            TableName = tableName
        };
        dataTable.Load(dbDataReader);
        return dataTable;
    }
}