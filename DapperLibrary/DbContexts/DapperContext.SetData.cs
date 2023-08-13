using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual int SetDataWithConnection(string connectionStringName, string? commandText, params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => SetDataWithConnectionAsync(connectionStringName, commandText, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<int> SetDataWithConnectionAsync(string connectionStringName, string? commandText,
        params object?[] values)
    {
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.Transaction = Transaction;
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
            dbCommand.PrepareCommandParameters(ParameterModel, commandText, values);

            int executeNonQueryAsync;
            try
            {
                if (DumpCommand)
                {
                    DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                }

                executeNonQueryAsync = PauseExecution ? 0 :
#if NET35 || NET40
                    (await dbCommand.ExecuteNonQueryAsync(Runner))!.Value;
#else
                    (await dbCommand.ExecuteNonQueryAsync())!;
#endif
            }
            catch (Exception e)
            {
                throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
            }

            if (((IDapperContextInternal)this).CommandBehaviorHelper!.CommandBehavior !=
                CommandBehavior.CloseConnection)
            {
                dbConnection.CloseConnection();
            }

            return executeNonQueryAsync;
        }
        catch (Exception e)
        {
            var thisException = new DapperContextException(e);
            if (ThrowExceptions)
            {
                throw thisException;
            }

            Exception = thisException;

            return -1;
        }
    }
}