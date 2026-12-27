using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public virtual T? GetScalar<T>(string connectionStringName, string? commandText, 
        params object?[] values)
    {
        return GetScalar<T>(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual Task<T?> GetScalarAsync<T>(string connectionStringName, string? commandText,
        params object?[] values)
    {
        return GetScalarAsync<T>(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual T? GetScalar<T>(string connectionStringName, string? commandText, 
        CommandType commandType, params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync =
            dapperContext.Runner.ExecuteAsync(() => GetScalarAsync<T>(connectionStringName, commandText, 
                commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<T?> GetScalarAsync<T>(string connectionStringName, 
        string? commandText, CommandType commandType, params object?[] values)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            // The command is disposed on every path, and the connection is released in the finally
            // block: previously a throwing command skipped the conditional close below, leaving the
            // connection open and checked out of the pool.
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
                T? executeScalarAsync;
                try
                {
                    if (dapperContext.DatabaseModel.DumpCommand)
                    {
                        dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                    }

                    if (dapperContext.PauseExecution)
                    {
                        executeScalarAsync = default;
                    }
                    else
                    {
                        executeScalarAsync = await dbCommand.ExecuteScalarAsync<T>(dapperContext.Runner);
                        if (values != null)
                        {
                            dapperContext.SetOutputParameterValues(values!, dbCommand);
                        }
                    }
                }
                catch (Exception e)
                {
                    throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
                }

                return executeScalarAsync;
            }
            finally
            {
                if (((DapperContext)dapperContext).Behavior.CommandBehavior != CommandBehavior.CloseConnection &&
                    !((DapperContext)dapperContext).Behavior.KeepOpen)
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

            return default;
        }
    }
}