using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Tables;

namespace DapperLibrary.DbContexts;

public static partial class ReadDataTableExtension
{
    extension(ICustomConnection customConnection)
    {
        public DataTable? ReadDataTableByPrimaryKeys(
            DataTable sourceTable)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() => 
                ReadDataTableByPrimaryKeysAsync(customConnection, sourceTable));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<DataTable?> ReadDataTableByPrimaryKeysAsync(
            DataTable sourceTable)
        {
            var table = (TableHavingRowsWithNullValue)sourceTable;
            var columnNames = table.ColumnNames?.Select(customConnection.Context.DatabaseModel.EncloseInIdentifiers).
                ToArray();
            var primaryKeyNames = table.PrimaryKeyNames.Select(customConnection.Context.DatabaseModel.EncloseInIdentifiers).
                ToArray();
            var rowWithNullValues = table.RowWithNullValues?.ToArray();
            var rowsWhere = new string[rowWithNullValues?.Length??0];
            var rowWhereValues = new object?[(rowWithNullValues?.Length??0) * primaryKeyNames.Length];
            if (rowWithNullValues != null)
            {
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
            }

            var strings = columnNames?.Select(customConnection.Context.DatabaseModel.EncloseInIdentifiers).ToArray()??[];
            var dataTable = await ((DapperContext)customConnection.Context).ConnectionOperations.GetDataTableAsync(
                customConnection.ConnectionStringName,
                @$"select {string.Join(", ", strings)} from 
                                {customConnection.Context.DatabaseModel.EncloseInIdentifiers(sourceTable.TableName)} where 
                                {string.Join(" or ", rowsWhere.Length == 0 ? new[] { "1=1" } : rowsWhere)}",
                rowWhereValues!);
            return dataTable;
        }
    }
}