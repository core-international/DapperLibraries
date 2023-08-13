using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual DbDataReader? GetDataReader(string? commandText, params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => GetDataReaderAsync(CommandBehavior.Default, commandText, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values)
    {
        return GetDataReaderAsync(CommandBehavior.Default, commandText, values);
    }

    public virtual DbDataReader? GetDataReader(CommandBehavior behavior, string? commandText, params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => GetDataReaderAsync(behavior, commandText, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<DbDataReader?> GetDataReaderAsync(CommandBehavior behavior, string? commandText,
        params object?[] values)
    {
        var dbConnection = CreateConnection(ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.Transaction = Transaction;
        await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
        dbCommand.PrepareCommandParameters(ParameterModel, commandText, values);
        DbDataReader? dataReader;
        try
        {
            if (DumpCommand)
            {
                DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            if (!PauseExecution)
            {
                dataReader =
                    await dbCommand.ExecuteReaderAsync(CommandBehavior | behavior
#if NET35 || NET40
                        , Runner
#endif
                    );
            }
            else
            {
                dataReader = null;
            }
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
        }

        DapperLibrary.Data.CommandBehaviorHelper.AddConnectionDataReaderInCommandBehaviorContainer(this,
            ConnectionStringToRead, dbCommand, dataReader);
        return dataReader;
    }
}