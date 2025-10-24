using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual DbDataReader? GetDataReaderWithConnection(string connectionStringName, string? commandText,
        params object?[] values)
    {
        return GetDataReaderWithConnection(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual Task<DbDataReader?> GetDataReaderWithConnectionAsync(string connectionStringName,
        string? commandText,
        params object?[] values)
    {
        return GetDataReaderWithConnectionAsync(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual DbDataReader? GetDataReaderWithConnection(string connectionStringName, string? commandText, CommandType commandType,
        params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => GetDataReaderWithConnectionAsync(connectionStringName,
            commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<DbDataReader?> GetDataReaderWithConnectionAsync(string connectionStringName, string? commandText, CommandType commandType,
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
            if (DumpCommand)
            {
                DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            DbDataReader? dataReader = null;
            if (!PauseExecution)
            {
                dataReader = await dbCommand.ExecuteReaderAsync(CommandBehavior
#if NET35 || NET40
                    , Runner
#endif
                    );
                if (values != null)
                {
                    this.SetOutputParameterValues(values!, dbCommand);
                }
            }

            if (dataReader != null)
            {
                DapperLibrary.Data.CommandBehaviorHelper.AddConnectionDataReaderInCommandBehaviorContainer(this,
                    connectionStringName, dbCommand, dataReader);
            }

            return dataReader;
        }
        catch (Exception e)
        {
            var thisException = new DapperContextException(e);
            if (ThrowExceptions)
            {
                throw thisException;
            }

            Exception = thisException;

            return null;
        }
    }
}