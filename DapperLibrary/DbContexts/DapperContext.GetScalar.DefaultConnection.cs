using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual T? GetScalar<T>(string? commandText, params object?[] values)
    {
        return GetScalarWithConnection<T>(ConnectionStringToRead, commandText, values);
    }

    public virtual async Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values)
    {
        var dbConnection = CreateConnection(ConnectionStringToRead);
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

        if (((IDapperContextInternal)this).CommandBehaviorHelper!.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbCommand.Connection.CloseConnection();
        }

        return executeScalarAsync;
    }
}