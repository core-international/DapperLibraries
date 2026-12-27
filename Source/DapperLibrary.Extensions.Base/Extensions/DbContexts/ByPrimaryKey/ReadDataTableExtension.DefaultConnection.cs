using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts;

public static partial class ReadDataTableExtension
{
    extension(IDapperContext dapperContext)
    {
        public Task<DataTable?> ReadDataTableByPrimaryKeysAsync(DataTable sourceTable)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].ReadDataTableByPrimaryKeysAsync(
                sourceTable);
        }

        public DataTable? ReadDataTableByPrimaryKeys(DataTable sourceTable)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)dapperContext).Runner.ExecuteAsync(() =>
                dapperContext[dapperContext.ConnectionStringToRead].ReadDataTableByPrimaryKeysAsync(
                    sourceTable));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }
    }
}