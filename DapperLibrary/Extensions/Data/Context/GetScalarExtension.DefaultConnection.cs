using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals;
using DapperLibrary.Internals.Extensions.Access;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetScalarExtension
{
    /// <summary>
    ///     Gets the scalar.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
    public static T? GetScalar<T>(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetScalarWithConnection<T>(dapperContext.ConnectionStringToRead, commandText, values);
    }

    /// <summary>
    ///     Gets a scalar value using the commandText.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
    public static async Task<T?> GetScalarAsync<T>(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, commandText, values);
        var executeScalarAsync = await dbCommand.ExecuteScalarAsync<T>();
        if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbCommand.Connection.CloseConnection();
        }

        return executeScalarAsync;
    }
}