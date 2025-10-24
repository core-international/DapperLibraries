#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
#else
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
#endif
using System;
using System.Linq;

namespace DapperLibrary.Model;

internal class DataTableItem
{
    private readonly DataRow _row;

    public DataTableItem(DataRow row)
    {
        _row = row;
    }

    public object? this[string columnName]
    {
        get
        {
            object? obj = null;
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