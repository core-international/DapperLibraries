using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;

/* Unmerged change from project 'DapperLibrary (net40)'
Before:
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Create;
After:
using DapperLibrary.Extensions;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Create;
*/

/* Unmerged change from project 'DapperLibrary (netstandard2.0)'
Before:
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Create;
After:
using DapperLibrary.Extensions;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Create;
*/

/* Unmerged change from project 'DapperLibrary (netstandard2.1)'
Before:
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Create;
After:
using DapperLibrary.Extensions;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Create;
*/
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Create;
using DapperLibrary.Model;
using DapperLibrary.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;


/* Unmerged change from project 'DapperLibrary (net40)'
Before:
namespace DapperLibrary.Extensions.Data.Access;
After:
namespace DapperLibrary.Internals.Extensions;
*/

/* Unmerged change from project 'DapperLibrary (netstandard2.0)'
Before:
namespace DapperLibrary.Extensions.Data.Access;
After:
namespace DapperLibrary.Internals.Extensions;
*/

/* Unmerged change from project 'DapperLibrary (netstandard2.1)'
Before:
namespace DapperLibrary.Extensions.Data.Access;
After:
namespace DapperLibrary.Internals.Extensions;
*/
namespace DapperLibrary.Internals.Extensions;

/// <summary>
///     DbCommandExtension class.
/// </summary>
internal static class DbCommandExtension
{

#if NET35 || NET45 || NET461 || NET5_0 || NET6_0 || NET7_0
    public static async Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand)
    {
        T? executeScalarAsync = default;
        var task = DapperTask.Run(null, new Action(() => { executeScalarAsync = (T)dbCommand.ExecuteScalar(); }));
        await task;
        return executeScalarAsync ?? default;
    }

#endif

#if NET35 || NET40
    /// <summary>
    /// Executes the reader asynchronous.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandBehavior">The command behavior.</param>
    /// <returns></returns>
    public static async Task<DbDataReader> ExecuteReaderAsync(this DbCommand dbCommand, CommandBehavior commandBehavior)
    {
        var connection = dbCommand.Connection;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        var task = DapperTask.Run(null, () => dbCommand.ExecuteReader(commandBehavior));
        return await task;
    }

#endif

    /// <summary>
    ///     Creates the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static void CreateDataTable(this DbCommand dbCommand, DataTable dataTable,
        int primaryKeySize, DatabaseModel dapperContext, ILogger? logger = null)
    {
        DapperTask.Run(null, () => dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, dapperContext, logger)).Wait();
    }

    /// <summary>
    ///     Creates the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="databaseModel"></param>
    /// <param name="logger">The logger.</param>
    public static async Task CreateDataTableAsync(this DbCommand dbCommand, DataTable dataTable,
        int primaryKeySize, DatabaseModel databaseModel, ILogger? logger = null)
    {
        var createTableSql = dataTable.GetCreateTableSql(databaseModel, primaryKeySize, logger);
        var connection = dbCommand.Connection;
        var notOpen = connection.State != ConnectionState.Open;
        if (notOpen)
        {
            await connection.OpenAsync();
        }

        dbCommand.CommandText = createTableSql;
        await dbCommand.ExecuteNonQueryAsync();
        CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{dataTable.TableName}");
        CacheUtility.Instance.RemoveValueFromCache("Tables");
        if (notOpen)
        {
            connection.CloseConnection();
        }
    }

    /// <summary>
    ///     Empties the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="databaseModel"></param>
    /// <param name="parameterModel"></param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    public static void EmptyDataTable(this DbCommand dbCommand, DatabaseModel databaseModel, ParameterModel parameterModel, string tableName, string where, params object[] values)
    {
        DapperTask.Run(null, () => dbCommand.EmptyDataTableAsync(databaseModel, parameterModel, tableName, where, values)).Wait();
    }

    /// <summary>
    ///     Empties the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="databaseModel"></param>
    /// <param name="parameterModel"></param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    public static async Task EmptyDataTableAsync(this DbCommand dbCommand, DatabaseModel databaseModel, ParameterModel parameterModel, string tableName, string where,
        params object[] values)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        dbCommand.CommandText = $"delete from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
        dbCommand.PrepareCommandParameters(parameterModel, dbCommand.CommandText, values);
        await dbCommand.ExecuteNonQueryAsync();
    }

#if NET35 || NET40
    public static Task<int> ExecuteNonQueryAsync(this DbCommand dbCommand)
    {
        return DapperTask.Run(null, dbCommand.ExecuteNonQuery);
    }
#endif

#if NET35 || NET40
    public static Task<DbDataReader> ExecuteReaderAsync(this DbCommand dbCommand)
    {
        return DapperTask.Run(null, () => dbCommand.ExecuteReader(CommandBehaviorContainer.Instance.CommandBehavior));
    }

#endif

#if NET40 || NETSTANDARD
    public static Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand)
    {
        return DapperTask.Run(null, () =>
        {
            object? executeScalar = dbCommand.ExecuteScalar();
            return (T?)(executeScalar == DBNull.Value ? default(T) : executeScalar);
        });
    }
#endif

    /// <summary>
    ///     Prepares the command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="parameterModel"></param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    public static string PrepareCommandParameters(this DbCommand dbCommand, ParameterModel parameterModel, string commandText, object[] values)
    {
        return parameterModel.PrepareCommandParameters.Invoke(dbCommand, commandText, values);
    }
}