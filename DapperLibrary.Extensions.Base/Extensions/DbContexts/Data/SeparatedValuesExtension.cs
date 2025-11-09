using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static class SeparatedValuesExtension
{
    public static string GetCommandText(this IDapperContext database, DataRow row)
    {
        var dataTable = row.Table;
        var values = dataTable.GetValues(row);
        if (string.IsNullOrEmpty(values))
        {
            return string.Empty;
        }

        return
            $"insert into {database.EncloseInIdentifiers(dataTable.TableName)}({GetColumnNames(dataTable, database)}) values " +
            $"({values})";
    }

    public static async Task SaveRowWithRawStatementAsync(this IDapperContext database, DataRow row)
    {
        var commandText = database.GetCommandText(row);
        if (!string.IsNullOrEmpty(commandText))
        {
            await database.SetDataAsync(commandText);
        }
    }

    public static DataTable SeparatedValuesToDataTable(this IDapperContext dapperContext, string allText,
        string separator)
    {
        var rows = allText.Replace("\r\n", "\n").Replace("\r", "\n").Split("\n");
        var dataTable = new DataTable();
        for (var index = 0; index <= rows.Length - 1; index++)
        {
            var row = rows[index];
            var value = row.Split(separator);
            if (index == 0)
            {
                for (var c = 0; c <= value.Length - 1; c++)
                {
                    dataTable.Columns.Add(value[c]);
                }
            }
            else
            {
                var r = dataTable.NewRow();
                for (var c = 0; c <= value.Length - 1; c++)
                {
                    r[c] = value[c];
                }

                dataTable.Rows.Add(r);
            }
        }

        return dataTable;
    }
    private static string GetColumnNames(DataTable dataTable, IDapperContext database)
    {
        return string.Join(", ",
            dataTable.Columns.Cast<DataColumn>().Select(c => database.EncloseInIdentifiers(c.ColumnName)).ToArray());
    }

}