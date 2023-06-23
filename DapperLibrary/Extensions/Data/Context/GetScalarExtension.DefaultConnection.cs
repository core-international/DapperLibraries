using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetScalarExtension
{
    public static T? GetScalar<T>(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetScalarWithConnection<T>(dapperContext.ConnectionStringToRead, commandText, values);
    }

    public static async Task<T?> GetScalarAsync<T>(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, commandText, values);
        T? executeScalarAsync;
        try
        {
            if (dapperContext.DumpCommand)
            {
                dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }
            executeScalarAsync = dapperContext.PauseExecution ? default : await dbCommand.ExecuteScalarAsync<T>();
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpCommand(), e);
        }
        if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbCommand.Connection.CloseConnection();
        }

        return executeScalarAsync;
    }
}