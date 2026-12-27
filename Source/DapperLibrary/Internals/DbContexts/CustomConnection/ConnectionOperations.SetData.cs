using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public virtual int SetData(string connectionStringName, string? commandText,
        params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() => SetDataAsync(connectionStringName,
            commandText, CommandType.Text, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual Task<int> SetDataAsync(string connectionStringName, string? commandText,
        params object?[] values)
    {
        return SetDataAsync(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual int SetData(string connectionStringName, string? commandText,
        CommandType commandType, params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            SetDataAsync(connectionStringName, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<int> SetDataAsync(string connectionStringName,
        string? commandText, CommandType commandType, params object?[] values)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            // Disposed on every path; the conditional close moves into a finally block so that a
            // throwing command no longer leaves the connection checked out of the pool.
            using var dbCommand = dbConnection.CreateCommand();
            try
            {
                if (dapperContext.CommandTimeout != null)
                {
                    dbCommand.CommandTimeout = dapperContext.CommandTimeout.Value;
                }

                dbCommand.CommandType = commandType;
                dbCommand.Transaction = dapperContext.Transaction;
                await dbConnection.OpenConnectionAsync(dapperContext.Runner);
                dbCommand.PrepareCommandParameters(dapperContext.DatabaseModel, dapperContext.ParameterModel, commandText, values);

                int executeNonQueryAsync;
                try
                {
                    if (dapperContext.DatabaseModel.DumpCommand)
                    {
                        dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                    }

                    var tableName = dapperContext.IsCreateAlterOrDropStatement(dbCommand);
                    if (!string.IsNullOrEmpty(tableName))
                    {
                        dapperContext.CleanCacheForTable(tableName);
                    }

                    executeNonQueryAsync = dapperContext.PauseExecution
                        ? 0
                        :
#if NET35 || NET40
                        (await dbCommand.ExecuteNonQueryAsync(dapperContext.Runner))!.Value;
#else
                        (await dbCommand.ExecuteNonQueryAsync())!;
#endif
                    if (values != null)
                    {
                        dapperContext.SetOutputParameterValues(values!, dbCommand);
                    }
                }
                catch (Exception e)
                {
                    throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
                }

                return executeNonQueryAsync;
            }
            finally
            {
                if (dapperContext.Behavior.CommandBehavior != CommandBehavior.CloseConnection &&
                    !dapperContext.Behavior.KeepOpen)
                {
                    dbConnection.CloseConnection();
                }
            }
        }
        catch (Exception e)
        {
            var thisException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw thisException;
            }

            dapperContext.Exception = thisException;

            return -1;
        }
    }
}