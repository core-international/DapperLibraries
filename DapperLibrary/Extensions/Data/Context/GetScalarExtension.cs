using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetScalarExtension
{
    /// <summary>
    ///     Gets the scalar.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static T? GetScalarWithConnection<T>(this DapperContext context, string connectionStringName,
        string commandText, params object[] values)
    {
        return context.Run(() => context.GetScalarWithConnectionAsync<T>(connectionStringName, commandText, values)).Result;
    }

    /// <summary>
    ///     Gets a scalar value using the commandText.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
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
                    dapperContext.DatabaseModel.DumpedCommand = dbCommand.DumpCommand();
                }
                executeScalarAsync = await dbCommand.ExecuteScalarAsync<T>();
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
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return default;
        }
    }
}