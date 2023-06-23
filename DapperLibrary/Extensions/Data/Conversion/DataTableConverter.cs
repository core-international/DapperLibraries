using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Model;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data.Conversion;

public static class DataTableConverter
{
    public static List<DataTable> ToChunks(this DataTable originalTable, int batchSize)
    {
        var tables = new List<DataTable>();
        var i = 0;
        var j = 1;
        var newDt = originalTable.Clone();
        newDt.TableName = "Table_" + j;
        newDt.Clear();
        foreach (DataRow row in originalTable.Rows)
        {
            var newRow = newDt.NewRow();
            newRow.ItemArray = row.ItemArray;
            newDt.Rows.Add(newRow);
            i++;
            if (i == batchSize)
            {
                tables.Add(newDt);
                j++;
                newDt = originalTable.Clone();
                newDt.TableName = "Table_" + j;
                newDt.Clear();
                i = 0;
            }
        }

        if (newDt.Rows.Count > 0)
        {
            tables.Add(newDt);
            j++;
            newDt = originalTable.Clone();
            newDt.TableName = "Table_" + j;
            newDt.Clear();
        }

        return tables;
    }

    public static IDataReader ToDataReader(this DataTable table)
    {
        return new DataTableReader(table);
    }

    public static string ToSelect(this DataTable dataTable, DatabaseModel databaseModel, string where = "0=1", params object[] values)
    {
        var columns = dataTable.Columns.Cast<DataColumn>().Select(c => databaseModel.EncloseInIdentifiers(c.ColumnName)).ToArray();
        return SelectCommandUtility.ToSelect(databaseModel, dataTable.TableName, where, values, columns);
    }

}