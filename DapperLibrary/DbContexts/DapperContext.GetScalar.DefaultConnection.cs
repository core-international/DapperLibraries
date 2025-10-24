using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual T? GetScalar<T>(string? commandText, params object?[] values)
    {
        return GetScalarWithConnection<T>(ConnectionStringToRead, commandText, CommandType.Text, values);
    }

    public virtual Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values)
    {
        return GetScalarAsync<T>(commandText, CommandType.Text, values);
    }

    public virtual T? GetScalar<T>(string? commandText, CommandType commandType, params object?[] values)
    {
        return GetScalarWithConnection<T>(ConnectionStringToRead, commandText, commandType, values);
    }

    public virtual async Task<T?> GetScalarAsync<T>(string? commandText, CommandType commandType, params object?[] values)
    {
        var dbConnection = CreateConnection(ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandType=commandType;
        dbCommand.Transaction = Transaction;
        await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
        dbCommand.PrepareCommandParameters(DatabaseModel, ParameterModel, commandText, values);
        T? executeScalarAsync;
        try
        {
            if (DumpCommand)
            {
                DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            if (PauseExecution)
            {
                executeScalarAsync = default;
            }
            else
            {
                executeScalarAsync = await dbCommand.ExecuteScalarAsync<T>(Runner);
                if (values != null)
                {
                    this.SetOutputParameterValues(values!, dbCommand);
                }
            }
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