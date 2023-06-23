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

public static partial class SetExtension
{
    public static int SetDataWithConnection(this DapperContext context, string connectionStringName,
        string commandText, params object[] values)
    {
        return context.RunAsync(() => context.SetDataWithConnectionAsync(connectionStringName, commandText, values)).WaitForTask();
    }

    public static async Task<int> SetDataWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, params object[] values)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            await DbConnectionUtility.OpenConnectionAsync(dbConnection);
            dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, commandText, values);

            int executeNonQueryAsync;
            try
            {
                if (dapperContext.DumpCommand)
                {
                    dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                }
                executeNonQueryAsync = dapperContext.PauseExecution ? 0 : (int)(await dbCommand.ExecuteNonQueryAsync())!;
            }
            catch (Exception e)
            {
                throw new DapperContextException(dbCommand.DumpCommand(), e);
            }
            if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
            {
                dbConnection.CloseConnection();
            }

            return executeNonQueryAsync;
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return -1;
        }
    }
}