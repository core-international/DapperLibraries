using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public static partial class TableExistsExtension
{
    extension(ICustomConnection customConnection)
    {
        public bool TableExists(string tableName)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync<bool>(() =>
                customConnection.TableExistsAsync(tableName));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public bool TableExists(DataTable dataTable)
        {
            return TableExists(customConnection, dataTable.TableName);
        }

        public async Task<bool> TableExistsAsync(DataTable dataTable)
        {
            return await TableExistsAsync(customConnection, dataTable.TableName);
        }
    }

    public static async Task<bool> TableExistsAsync(this ICustomConnection customConnection,
        string tableName)
    {
        try
        {
            var connection = ((DapperContext)customConnection.Context).CreateConnection(customConnection.ConnectionStringName);
            if (await connection.TableExistsAsync(tableName, ((DapperContext)customConnection.Context).Runner))
            {
                return true;
            }

            return false;
        }
        catch (Exception e)
        {
            customConnection.Context.DatabaseModel.Logger?.LogError(
#if NET35
                e,
#else
                0,
#endif
                e.Message);
            var dapperContextException = new DapperContextException(e);
            if (customConnection.Context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            customConnection.Context.Exception = dapperContextException;

            return false;
        }
    }

}