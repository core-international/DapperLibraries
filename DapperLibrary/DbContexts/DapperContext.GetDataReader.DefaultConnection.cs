using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual DbDataReader? GetDataReader(string? commandText, params object?[] values)
    {
        return GetDataReader(commandText, CommandType.Text, values);
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values)
    {
        return GetDataReaderAsync(commandText, CommandType.Text, values);
    }

    public virtual DbDataReader? GetDataReader(CommandBehavior behavior, string? commandText, params object?[] values)
    {
        return GetDataReader(behavior, commandText, CommandType.Text, values);
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(CommandBehavior behavior, string? commandText,
        params object?[] values)
    {
        return GetDataReaderAsync(behavior, commandText, CommandType.Text, values);
    }
    public virtual DbDataReader? GetDataReader(string? commandText, CommandType commandType, params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => GetDataReaderAsync(CommandBehavior.Default, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(string? commandText, CommandType commandType, params object?[] values)
    {
        return GetDataReaderAsync(CommandBehavior.Default, commandText, commandType, values);
    }

    public virtual DbDataReader? GetDataReader(CommandBehavior behavior, string? commandText, CommandType commandType, params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => GetDataReaderAsync(behavior, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<DbDataReader?> GetDataReaderAsync(CommandBehavior behavior, string? commandText, CommandType commandType,
        params object?[] values)
    {
        var dbConnection = CreateConnection(ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandType = commandType;
        dbCommand.Transaction = Transaction;
        await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
        dbCommand.PrepareCommandParameters(DatabaseModel, ParameterModel, commandText, values);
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
                if (values != null)
                {
                    this.SetOutputParameterValues(values!, dbCommand);
                }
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