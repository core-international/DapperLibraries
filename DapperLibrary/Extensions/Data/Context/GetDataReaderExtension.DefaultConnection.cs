using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Internals;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataReaderExtension
{
    public static DbDataReader GetDataReader(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        DbConnectionUtility.OpenConnectionAsync(dbConnection).Wait();
        dbCommand.PrepareCommandParameters(commandText, values);

        var dataReader = dbCommand.ExecuteReader(CommandBehaviorContainer.Instance.CommandBehavior);
        CommandBehaviorContainerUtility.AddConnectionDataReaderInCommandBehaviorContainer(dapperContext, dapperContext.ConnectionStringToRead, dbCommand, dataReader);
        return dataReader;
    }

    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static async Task<IDataReader> GetDataReaderAsync(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(commandText, values);

        var dataReader = await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior);
        CommandBehaviorContainerUtility.AddConnectionDataReaderInCommandBehaviorContainer(dapperContext, dapperContext.ConnectionStringToRead, dbCommand, dataReader);
        return dataReader;
    }
}