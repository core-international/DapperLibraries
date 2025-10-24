using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Data.Context;

public static partial class CreateTableIfNotExistsExtension
{
    public static bool CreateTableIfNotExistsWithConnection(this IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, int primaryKeySize, ILogger? logger = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => CreateTableIfNotExistsWithConnectionAsync(context, connectionStringName, dataTable, primaryKeySize, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<bool> CreateTableIfNotExistsWithConnectionAsync(this IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, int primaryKeySize, ILogger? logger = null)
    {
        try
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            if (!await dbConnection.TableExistsAsync(dataTable?.TableName??string.Empty, context.Runner))
            {
                var dbCommand = dbConnection.CreateCommand();
                dbCommand.Transaction = context.Transaction;
                await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, context.DatabaseModel, context.PauseExecution, context.Runner, logger);
            }

            if (((IDapperContextInternal)context).CommandBehaviorHelper!.CommandBehavior != CommandBehavior.CloseConnection)
            {
                dbConnection.CloseConnection();
            }

            return true;
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            context.Exception = dapperContextException;

            return false;
        }
    }
}