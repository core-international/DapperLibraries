using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Internals;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataReaderExtension
{
    /// <summary>
    ///     Gets the data reader.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static DbDataReader GetDataReaderWithConnection(this DapperContext context,
        string connectionStringName,
        string commandText, params object[] values)
    {
        return context.Run(() => context.GetDataReaderWithConnectionAsync(connectionStringName,
            commandText, values)).Result;
    }

    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static async Task<DbDataReader> GetDataReaderWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, commandText, values);

        var dataReader = await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior);
        CommandBehaviorContainerUtility.AddConnectionDataReaderInCommandBehaviorContainer(dapperContext, connectionStringName, dbCommand, dataReader);

        return dataReader;
    }
}