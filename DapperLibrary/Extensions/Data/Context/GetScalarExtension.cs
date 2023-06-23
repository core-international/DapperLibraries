using System;
using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetScalarExtension
{
    public static T? GetScalarWithConnection<T>(this DapperContext context, string connectionStringName,
        string commandText, params object[] values)
    {
        return context.RunAsync(() => context.GetScalarWithConnectionAsync<T>(connectionStringName, commandText, values)).WaitForTask();
    }

    public static async Task<T?> GetScalarWithConnectionAsync<T>(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, params object[] values)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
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
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return default;
        }
    }
}