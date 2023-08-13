using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Tables;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Data.Context;

public static partial class ReadDataTableExtension
{
    public static DataTable? ReadDataTableByPrimaryKeysWithConnection(this IDapperContext context,
        string connectionStringToRead, DataTable sourceTable, ILogger? logger = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => ReadDataTableByPrimaryKeysWithConnectionAsync(context,
            connectionStringToRead, sourceTable, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<DataTable?> ReadDataTableByPrimaryKeysWithConnectionAsync(this IDapperContext dapperContext,
        string connectionStringToRead, DataTable sourceTable, ILogger? logger = null)
    {
        var table = (TableHavingRowsWithNullValue)sourceTable;
        var columnNames = table.ColumnNames.Select(dapperContext.EncloseInIdentifiers).ToArray();
        var primaryKeyNames = table.PrimaryKeyNames.Select(dapperContext.EncloseInIdentifiers).ToArray();
        var rowWithNullValues = table.RowWithNullValues.ToArray();
        var rowsWhere = new string[rowWithNullValues.Length];
        var rowWhereValues = new object?[rowWithNullValues.Length * primaryKeyNames.Length];
        for (var r = 0; r < rowWithNullValues.Length; r++)
        {
            var offset = r * primaryKeyNames.Length;
            var rowWhere = new string[primaryKeyNames.Length];
            for (var c = 0; c < primaryKeyNames.Length; c++)
            {
                rowWhere[c] = $"{primaryKeyNames[c]}={{{r * primaryKeyNames.Length + c}}}";
                rowWhereValues[offset + c] = table[r, table.PrimaryKeyNames[c]];
            }

            rowsWhere[r] = $"({string.Join(" and ", rowWhere)})";
        }

        var strings = columnNames.Select(dapperContext.EncloseInIdentifiers).ToArray();
        var dataTable = await dapperContext.GetDataTableWithConnectionAsync(connectionStringToRead,
            $"select {string.Join(", ", strings)} from {dapperContext.EncloseInIdentifiers(sourceTable.TableName)} where {string.Join(" or ", rowsWhere.Length == 0 ? new[] { "1=1" } : rowsWhere)}",
            logger, rowWhereValues!);
        return dataTable;
    }
}