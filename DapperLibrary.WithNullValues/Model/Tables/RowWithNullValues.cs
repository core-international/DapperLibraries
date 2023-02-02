using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Extensions.BaseTypes;

namespace DapperLibrary.Model.Tables;

public class RowWithNullValues: IEnumerable<KeyValuePair<string, object>>
{
    public RowWithNullValues(DataRow dataRow)
    {
        Row = dataRow;
    }

    public object? this[int index]
    {
        get => Row.GetValue(index);
        set => Row.SetValue(index, value);
    }

    public object? this[string index]
    {
        get => Row.GetValue(index);
        set => Row.SetValue(index, value);
    }

    public static implicit operator RowWithNullValues(DataRow row)
    {
        return new RowWithNullValues(row);
    }

    public static implicit operator DataRow(RowWithNullValues row)
    {
        return row.Row;
    }

    public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
    {

        return AsKeyValuePairs.GetEnumerator();
    }

    public KeyValuePair<string, object>[] ToKeyValuePairs()
    {
        return AsKeyValuePairs.ToArray();
    }

    public IEnumerable<KeyValuePair<string, object>> AsKeyValuePairs
    {
        get
        {
            return Row.Table.Columns.Cast<DataColumn>()
                .Select(i => new KeyValuePair<string, object>(i.ColumnName, Row[i.ColumnName]));
        }
    }

    public DataRow Row { get; }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}