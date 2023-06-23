using System;
using System.Data;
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
    public static DbDataReader? GetDataReader(this DapperContext context,
        string commandText, params object[] values)
    {
        return context.RunAsync(() => GetDataReaderAsync(context, CommandBehavior.Default, commandText, values)).WaitForTask();
    }

    public static Task<DbDataReader?> GetDataReaderAsync(this DapperContext context, string commandText, params object[] values)
    {
        return GetDataReaderAsync(context, CommandBehavior.Default, commandText, values);
    }

    public static DbDataReader? GetDataReader(this DapperContext context, CommandBehavior behavior,
        string commandText, params object[] values)
    {
        return context.RunAsync(() => GetDataReaderAsync(context, behavior, commandText, values)).WaitForTask();
    }

    public static async Task<DbDataReader?> GetDataReaderAsync(this DapperContext context, CommandBehavior behavior,
        string commandText, params object[] values)
    {
        var dbConnection = context.CreateConnection(context.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(context.ParameterModel, commandText, values);
        DbDataReader? dataReader;
        try
        {
            if (context.DumpCommand)
            {
                context.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            if (!context.PauseExecution)
            {
                dataReader =
                    await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior | behavior);
            }
            else
            {
                dataReader = null;
            }
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpCommand(), e);
        }
        CommandBehaviorContainerUtility.AddConnectionDataReaderInCommandBehaviorContainer(context, context.ConnectionStringToRead, dbCommand, dataReader);
        return dataReader;
    }
}