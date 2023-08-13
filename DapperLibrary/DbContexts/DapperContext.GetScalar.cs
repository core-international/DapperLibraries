using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual T? GetScalarWithConnection<T>(string connectionStringName, string? commandText, params object?[] values)
    {
        var runAsync =
            Runner.ExecuteAsync(() => GetScalarWithConnectionAsync<T>(connectionStringName, commandText, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<T?> GetScalarWithConnectionAsync<T>(string connectionStringName, string? commandText,
        params object?[] values)
    {
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.Transaction = Transaction;
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
            dbCommand.PrepareCommandParameters(ParameterModel, commandText, values);
            T? executeScalarAsync;
            try
            {
                if (DumpCommand)
                {
                    DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                }

                executeScalarAsync = PauseExecution ? default : await dbCommand.ExecuteScalarAsync<T>(Runner);
            }
            catch (Exception e)
            {
                throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
            }

            if (((IDapperContextInternal)this).CommandBehaviorHelper!.CommandBehavior !=
                CommandBehavior.CloseConnection)
            {
                dbCommand.Connection.CloseConnection();
            }

            return executeScalarAsync;
        }
        catch (Exception e)
        {
            var thisException = new DapperContextException(e);
            if (ThrowExceptions)
            {
                throw thisException;
            }

            Exception = thisException;

            return default;
        }
    }
}