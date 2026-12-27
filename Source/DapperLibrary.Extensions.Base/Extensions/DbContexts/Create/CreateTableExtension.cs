using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts;

public static partial class CreateTableExtension
{
    extension(ICustomConnection customConnection)
    {
        public DbCommand? CreateTableIfNotExists(
            DataTable dataTable, string tableName,
            int primaryKeySize)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
                customConnection.CreateTableIfNotExistsAsync(
                    tableName, dataTable, primaryKeySize));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<DbCommand> CreateTableIfNotExistsAsync(
            string tableName, DataTable dataTable, int primaryKeySize)
        {
            var dbConnection = customConnection.Context.CreateConnection(customConnection.ConnectionStringName);
            var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName,
                primaryKeySize, customConnection.Context.DatabaseModel, customConnection.Context.PauseExecution,
                customConnection.Context.Runner,
                customConnection.Context.Transaction, customConnection.Context.CommandTimeout,
                customConnection.Context.DatabaseModel.Logger);
#pragma warning disable CS8603
            return command;
#pragma warning restore CS8603
        }
    }
}