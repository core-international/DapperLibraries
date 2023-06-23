using System;
using System.Data.Common;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Internals;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataReaderExtension
{
    public static DbDataReader? GetDataReaderWithConnection(this DapperContext context,
        string connectionStringName,
        string commandText, params object[] values)
    {
        return context.RunAsync(() => context.GetDataReaderWithConnectionAsync(connectionStringName,
            commandText, values)).WaitForTask();
    }

    public static async Task<DbDataReader?> GetDataReaderWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, params object[] values)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            await DbConnectionUtility.OpenConnectionAsync(dbConnection);
            dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, commandText, values);
            if (dapperContext.DumpCommand)
            {
                dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }
            DbDataReader? dataReader=null;
            if (!dapperContext.PauseExecution)
            {
                dataReader = await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior);
            }
            if (dataReader != null)
            {
                CommandBehaviorContainerUtility.AddConnectionDataReaderInCommandBehaviorContainer(dapperContext,
                    connectionStringName, dbCommand, dataReader);
            }
            return dataReader;
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return null;
        }
    }

}