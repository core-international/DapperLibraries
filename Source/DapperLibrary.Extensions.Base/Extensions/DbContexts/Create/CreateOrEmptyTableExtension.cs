using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Progress;

namespace DapperLibrary.DbContexts;

public static partial class CreateOrEmptyTableExtension
{
    extension(ICustomConnection customConnection)
    {
        public bool CreateOrEmptyTable(
            DataTable? dataTable, int primaryKeySize, bool emptyTable,
            IProgressNotifier? progressNotifier = null)
        {
            return customConnection.CreateOrEmptyTable(dataTable,
                primaryKeySize, emptyTable, string.Empty,
                default(object).EmptyArray(), progressNotifier);
        }

        public bool CreateOrEmptyTable(
            DataTable? dataTable, int primaryKeySize,
            bool emptyTable, string where, object?[] values,
            IProgressNotifier? progressNotifier = null)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
                customConnection.Context.WithConnection.CreateOrEmptyTableAsync(
                    customConnection.ConnectionStringName, dataTable,
                    primaryKeySize, emptyTable, where, values));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<bool> CreateOrEmptyTableAsync(
            DataTable? dataTable, int primaryKeySize, bool emptyTable,
            IProgressNotifier? progressNotifier = null)
        {
            return await customConnection.CreateOrEmptyTableAsync(dataTable,
                primaryKeySize, emptyTable, string.Empty,
                default(object).EmptyArray());
        }

        public Task<bool> CreateOrEmptyTableAsync(
            DataTable? dataTable, int primaryKeySize, bool emptyTable, string where, object?[] values)
        {
            return customConnection.CreateOrEmptyTableAsync(
                dataTable, primaryKeySize, emptyTable, where, values);
        }

        public async Task<int?> CreateOrEmptyTableAsync(DataTable? dataTable, int primaryKeySize, bool emptyTable, 
            string where, object?[] values, IProgressNotifier? progressNotifier)
        {
            var dbConnection = customConnection.Context.CreateConnection(customConnection.ConnectionStringName);
            await dbConnection.OpenConnectionAsync(customConnection.Context.Runner);
            var dbCommand = dbConnection.CreateCommand();
            if (customConnection.Context.CommandTimeout != null)
            {
                dbCommand.CommandTimeout = customConnection.Context.CommandTimeout.Value;
            }
            dbCommand.Transaction = customConnection.Context.Transaction;
            if (!await dbConnection.TableExistsAsync(dataTable?.TableName ?? String.Empty, customConnection.Context.Runner))
            {
                return await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, customConnection.Context.DatabaseModel,
                    customConnection.Context.PauseExecution, customConnection.Context.Runner, customConnection.Context.DatabaseModel.Logger);
            }

            if (emptyTable)
            {
                return await dbCommand.EmptyDataTableAsync(customConnection.Context.DatabaseModel, customConnection.Context.ParameterModel,
                    dataTable?.TableName ?? String.Empty, where, customConnection.Context.PauseExecution, customConnection.Context.Runner,
                    values);
            }

            return null;
        }

    }
}