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
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.Data.Wrappers.Base;

namespace DapperLibrary.Data.Wrappers;

public class WritableTuplesWrapper : WrapperBase
{
    private DataTable? _dataTable;

    public WritableTuplesWrapper(KeyValuePair<string, object>[][] columnValues, string? tableName)
    {
        InitDataTable(columnValues, tableName);
    }

    public override DataTable? DataTable
    {
        get => _dataTable;
        protected internal set => _dataTable = value;
    }

    public override string? TableName { get; protected internal set; }

    public static implicit operator DataTable?(WritableTuplesWrapper writableTuplesWrapper)
    {
        return writableTuplesWrapper.DataTable;
    }

    public static implicit operator DbDataReader(WritableTuplesWrapper writableTuplesWrapper)
    {
        return new DataTableReader(writableTuplesWrapper.DataTable?? new DataTable());
    }

    private void InitDataTable(KeyValuePair<string, object>[][] writableTuples, string? tableName)
    {
        TableName = tableName;
        _dataTable = new DataTable(TableName);
        var firstOrDefault = writableTuples.FirstOrDefault();
        if (firstOrDefault != null)
        {
            foreach (var writableTuple in firstOrDefault)
            {
                _dataTable.Columns.Add(writableTuple.Key);
                _dataTable.Columns[writableTuple.Key].DataType = writableTuple.Value.GetType();
            }
        }

        foreach (var writableTuples1 in writableTuples)
        {
            var dataRow = _dataTable.NewRow();
            foreach (var writableTuple in writableTuples1)
            {
                dataRow[writableTuple.Key] = writableTuple.Value;
            }

            _dataTable.Rows.Add(dataRow);
        }
    }
}