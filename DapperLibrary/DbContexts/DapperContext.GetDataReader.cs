using System;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual DbDataReader? GetDataReaderWithConnection(string connectionStringName, string? commandText,
        params object?[] values)
    {
        var runAsync = Runner.ExecuteAsync(() => GetDataReaderWithConnectionAsync(connectionStringName,
            commandText, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<DbDataReader?> GetDataReaderWithConnectionAsync(string connectionStringName, string? commandText,
        params object?[] values)
    {
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.Transaction = Transaction;
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
            dbCommand.PrepareCommandParameters(ParameterModel, commandText, values);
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