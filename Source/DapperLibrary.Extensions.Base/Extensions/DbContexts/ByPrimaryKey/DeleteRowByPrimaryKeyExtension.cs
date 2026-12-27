using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts;

public static partial class DeleteRowByPrimaryKeyExtension
{
    extension(ICustomConnection customConnection)
    {
        public string? DeleteRowByPrimaryKey(DataRow tableRow,
            int chunkSize)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
                customConnection.DeleteRowByPrimaryKeyAsync(tableRow, chunkSize));
            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<string> DeleteRowByPrimaryKeyAsync(DataRow tableRow, int chunkSize)
        {
            var clonedTable = tableRow.Table.Clone();

            var dataRow = clonedTable.NewRow();
            dataRow.ItemArray = tableRow.ItemArray;
            clonedTable.Rows.Add(dataRow);
            await customConnection.DeleteRowsByPrimaryKeysAsync(clonedTable,
                chunkSize);
            tableRow.AcceptChanges();
            return string.Empty;
        }
    }
}