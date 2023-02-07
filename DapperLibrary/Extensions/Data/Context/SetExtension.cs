using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     SetExtension class.
/// </summary>
public static partial class SetExtension
{
    /// <summary>
    ///     Sets the data.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static int SetDataWithConnection(this DapperContext context, string connectionStringName,
        string commandText, params object[] values)
    {
        return context.Run(() => context.SetDataWithConnectionAsync(connectionStringName, commandText, values)).Result;
    }

    /// <summary>
    ///     Executes the non query.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Int32.</returns>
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
                    dapperContext.DatabaseModel.DumpedCommand = dbCommand.DumpCommand();
                }
                executeNonQueryAsync = await dbCommand.ExecuteNonQueryAsync();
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
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return -1;
        }
    }
}