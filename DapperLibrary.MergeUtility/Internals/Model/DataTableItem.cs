using System;
using System.Data;
using System.Linq;

namespace DapperLibrary.Internals.Model;

internal class DataTableItem
{
    private readonly DataRow _row;

    public DataTableItem(DataRow row)
    {
        _row = row;
    }

    public object this[string columnName]
    {
        get
        {
            object obj = null;
            if (_row.Table.Columns.Cast<DataColumn>()
                .Any(c =>
                    string.Compare(c.ColumnName, columnName, StringComparison.InvariantCultureIgnoreCase) == 0))
            {
                obj = _row[columnName];
            }

            return obj;
        }
    }
}