using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Internals.Data.Wrappers.Base;

namespace DapperLibrary.Internals.Data.Wrappers;

public class WritableTuplesWrapper : WrapperBase
{
    private DataTable _dataTable;

    public WritableTuplesWrapper(KeyValuePair<string, object>[][] columnValues, string tableName)
    {
        InitDataTable(columnValues, tableName);
    }

    public override DataTable DataTable
    {
        get
        {
            if (_dataTable == null)
            {
            }

            return _dataTable;
        }
        protected set => _dataTable = value;
    }

    public override string TableName { get; protected set; }

    public static implicit operator DataTable(WritableTuplesWrapper writableTuplesWrapper)
    {
        return writableTuplesWrapper.DataTable;
    }

    public static implicit operator DbDataReader(WritableTuplesWrapper writableTuplesWrapper)
    {
        return new DataTableReader(writableTuplesWrapper.DataTable);
    }

    private void InitDataTable(KeyValuePair<string, object>[][] writableTuples, string tableName)
    {
        TableName = tableName;
        _dataTable = new DataTable(TableName);
        var firstOrDefault = writableTuples.FirstOrDefault();
        if (firstOrDefault != null)
        {
            foreach (var writableTuple in firstOrDefault)
            {
                _dataTable.Columns.Add(writableTuple.Key);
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