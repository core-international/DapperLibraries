using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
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
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, commandText, values);

        var executeNonQueryAsync = await dbCommand.ExecuteNonQueryAsync();
        if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbConnection.CloseConnection();
        }

        return executeNonQueryAsync;
    }
}