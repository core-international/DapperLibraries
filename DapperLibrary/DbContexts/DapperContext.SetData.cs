using DapperLibrary.Statements;
using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data.Context;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual int SetDataWithConnection(string connectionStringName, string? commandText, params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => SetDataWithConnectionAsync(connectionStringName, commandText, CommandType.Text, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual Task<int> SetDataWithConnectionAsync(string connectionStringName, string? commandText,
        params object?[] values)
    {
        return SetDataWithConnectionAsync(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual int SetDataWithConnection(string connectionStringName, string? commandText, CommandType commandType, params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => SetDataWithConnectionAsync(connectionStringName, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<int> SetDataWithConnectionAsync(string connectionStringName, string? commandText, CommandType commandType,
        params object?[] values)
    {
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.CommandType = commandType;
            dbCommand.Transaction = Transaction;
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
            dbCommand.PrepareCommandParameters(DatabaseModel, ParameterModel, commandText, values);

            int executeNonQueryAsync;
            try
            {
                if (DumpCommand)
                {
                    DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                }

                var tableName = this.IsCreateAlterOrDropStatement(dbCommand);
                if (!string.IsNullOrEmpty(tableName))
                {
                    this.CleanCacheForTable(tableName);
                }

                executeNonQueryAsync = PauseExecution ? 0 :
#if NET35 || NET40
                    (await dbCommand.ExecuteNonQueryAsync(Runner))!.Value;
#else
                    (await dbCommand.ExecuteNonQueryAsync())!;
#endif
                if (values != null)
                {
                    this.SetOutputParameterValues(values!, dbCommand);
                }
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