using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Data;

namespace DapperLibrary.Tables;

public class TableHavingRowsWithNullValue : IEnumerable<RowWithNullValues>
{
    public TableHavingRowsWithNullValue(DataTable? table)
    {
        Table = table;
    }

    public object? this[int rowIndex, int index]
    {
        get => Table?.Rows[rowIndex].GetValue(index);
        set => Table?.Rows[rowIndex].SetValue(index, value);
    }

    public object? this[int rowIndex, string columnName]
    {
        get => Table?.Rows[rowIndex].GetValue(columnName);
        set => Table?.Rows[rowIndex].SetValue(columnName, value);
    }

    public RowWithNullValues this[int rowIndex] => Table?.Rows[rowIndex];

    public DataRowCollection? Rows => Table?.Rows;

    public IEnumerable<RowWithNullValues>? RowWithNullValues => Table?.Rows.Cast<DataRow>().Select(r=>(RowWithNullValues)r);

    public DataColumnCollection? Columns => Table?.Columns;

    public DataColumn[]? PrimaryKey
    {
        get { return Table?.PrimaryKey; }
        set { Table?.PrimaryKey = value??new DataColumn[0]; }
    }

    public DataTable? Table { get; }

    public string? TableName
    {
        get { return Table?.TableName; }
        set => Table?.TableName = value;
    }

    public IEnumerator<RowWithNullValues> GetEnumerator()
    {
        return (Table?.Rows.Cast<DataRow>() ?? []).Select(r => (RowWithNullValues)r).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public string[]? ColumnNames
    {
        get { return Columns?.Cast<DataColumn>().Select(c => c.ColumnName).ToArray(); }
    }

    public string[] PrimaryKeyNames
    {
        get { return PrimaryKey?.Select(c => c.ColumnName).ToArray()??[]; }
    }

    public static implicit operator TableHavingRowsWithNullValue(DataTable? table)
    {
        return new TableHavingRowsWithNullValue(table);
    }

    public static implicit operator DataTable?(TableHavingRowsWithNullValue value)
    {
        return value.Table;
    }
}