using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals;
using DapperLibrary.Internals.Extensions.Access;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataReaderExtension
{
    public static DbDataReader GetDataReader(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return GetDataReaderAsync(dapperContext, commandText, values).Result;
    }

    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static async Task<DbDataReader> GetDataReaderAsync(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, commandText, values);

        var dataReader = await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior);
        CommandBehaviorContainerUtility.AddConnectionDataReaderInCommandBehaviorContainer(dapperContext, dapperContext.ConnectionStringToRead, dbCommand, dataReader);
        return dataReader;
    }
}