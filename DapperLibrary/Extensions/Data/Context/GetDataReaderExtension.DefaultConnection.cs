using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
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
    /// <summary>
    /// Gets the data reader.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static DbDataReader GetDataReader(this DapperContext context,
        string commandText, params object[] values)
    {
        return context.Run(() => GetDataReaderAsync(context, CommandBehavior.Default, commandText, values)).Result;
    }

    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static Task<DbDataReader> GetDataReaderAsync(this DapperContext context, string commandText, params object[] values)
    {
        return GetDataReaderAsync(context, CommandBehavior.Default, commandText, values);
    }

    /// <summary>
    /// Gets the data reader.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="behavior">The behavior.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static DbDataReader GetDataReader(this DapperContext context, CommandBehavior behavior,
        string commandText, params object[] values)
    {
        return context.Run(() => GetDataReaderAsync(context, behavior, commandText, values)).Result;
    }

    /// <summary>
    /// Gets the data reader asynchronous.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="behavior">The behavior.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static async Task<DbDataReader> GetDataReaderAsync(this DapperContext context, CommandBehavior behavior,
        string commandText, params object[] values)
    {
        var dbConnection = context.CreateConnection(context.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(context.ParameterModel, commandText, values);
        DbDataReader dataReader;
        try
        {
            if (context.DumpCommand)
            {
                context.DatabaseModel.DumpedCommand = dbCommand.DumpCommand();
            }
            dataReader = await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior | behavior);
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpCommand(), e);
        }
        CommandBehaviorContainerUtility.AddConnectionDataReaderInCommandBehaviorContainer(context, context.ConnectionStringToRead, dbCommand, dataReader);
        return dataReader;
    }
}