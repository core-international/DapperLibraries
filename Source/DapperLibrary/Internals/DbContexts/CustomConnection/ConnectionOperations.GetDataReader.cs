using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public virtual DbDataReader? GetDataReader(string connectionStringName, string? commandText,
        params object?[] values)
    {
        return GetDataReader(connectionStringName, dapperContext.Behavior.CommandBehavior, commandText, CommandType.Text, values);
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(string connectionStringName,
        string? commandText, params object?[] values)
    {
        return GetDataReaderAsync(connectionStringName, dapperContext.Behavior.CommandBehavior, commandText, CommandType.Text, values);
    }

    public virtual DbDataReader? GetDataReader(string connectionStringName, CommandBehavior commandBehavior,
        string? commandText,
        CommandType commandType, params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            GetDataReaderAsync(connectionStringName, commandBehavior, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<DbDataReader?> GetDataReaderAsync(string connectionStringName,
        CommandBehavior commandBehavior,
        string? commandText, CommandType commandType, params object?[]? values)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            if (dapperContext.CommandTimeout != null)
            {
                dbCommand.CommandTimeout = dapperContext.CommandTimeout.Value;
            }

            dbCommand.CommandType = commandType;
            dbCommand.Transaction = dapperContext.Transaction;
            await dbConnection.OpenConnectionAsync(dapperContext.Runner);
            dbCommand.PrepareCommandParameters(dapperContext.DatabaseModel, dapperContext.ParameterModel, commandText, values);
            if (dapperContext.DatabaseModel.DumpCommand)
            {
                dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            DbDataReader? dataReader = null;
            if (!dapperContext.PauseExecution)
            {
                dataReader = await dbCommand.ExecuteReaderAsync(commandBehavior
#if NET35 || NET40
                    , dapperContext.Runner
#endif
                );
                if (values != null)
                {
                    dapperContext.SetOutputParameterValues(values!, dbCommand);
                }
            }

            if (dataReader != null)
            {
                CommandBehaviorInternal.AddConnectionDataReaderInCommandBehaviorContainer(
                    dapperContext, connectionStringName, dbCommand, dataReader);
            }

            return dataReader;
        }
        catch (Exception e)
        {
            var thisException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw thisException;
            }

            dapperContext.Exception = thisException;

            return null;
        }
    }
}