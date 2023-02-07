using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary.Internals.Extensions;

/// <summary>
///     DbConnectionExtension class.
/// </summary>
internal static class DbConnectionExtension
{
    /// <summary>
    ///     Closes the connection.
    /// </summary>
    /// <param name="connection">The connection.</param>
    public static void CloseConnection(this DbConnection connection)
    {
        connection.Close();
        KeyValuePair<string, List<Tuple>> keyValuePair = default;
        Tuple? tuple = null;
        var dapperContext = DapperContext.Instances.FirstOrDefault(dc => FindConnection(dc.CommandBehaviorContainer, connection, ref keyValuePair, ref tuple));
        if (dapperContext != null)
        {
            keyValuePair.Value.Remove(tuple!);
        }
    }

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dbConnection">The database connection.</param>
    /// <param name="loadedEntityTable">The loaded entity table.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="databaseModel"></param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static DbCommand CreateTableIfNotExists(this DbConnection dbConnection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, DatabaseModel databaseModel, ILogger? logger = null)
    {
        return DapperTask.Run(null, () => dbConnection.CreateTableIfNotExistsAsync(loadedEntityTable, tableName, primaryKeySize, databaseModel, logger)).Result;
    }

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="connection">The database connection.</param>
    /// <param name="loadedEntityTable">The loaded table.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="databaseModel"></param>
    /// <param name="logger">The logger.</param>
    /// <returns>DbCommand.</returns>
    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this DbConnection connection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, DatabaseModel databaseModel,
        ILogger? logger = null)
    {
        var dbCommand = connection.CreateCommand();
        if (!await connection.TableExistsAsync(tableName))
        {
            var dataTable = loadedEntityTable.Clone();
            dataTable.TableName = tableName;
            dbCommand.CommandText = databaseModel.GetCreateTableSql(dataTable, primaryKeySize, logger);
            var isClosed = connection.State != ConnectionState.Open;
            if (isClosed)
            {
                await connection.OpenAsyncInternal();
            }

            await dbCommand.ExecuteNonQueryAsync();
            CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{dataTable.TableName}");
            CacheUtility.Instance.RemoveValueFromCache("Tables");
            if (isClosed)
            {
                connection.CloseConnection();
            }
        }

        return dbCommand;
    }

#if NET35 || NET40 || NET45 || NET461 || NETSTANDARD
    public static async Task<DbDataReader> ExecuteReaderAsync(this DbConnection connection, string commandText)
    {
        var dbCommand = connection.CreateCommand();
        dbCommand.CommandText = commandText;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsyncInternal();
        }

        return await DapperTask.Run(null, () => dbCommand.ExecuteReader(CommandBehaviorContainer.Instance.CommandBehavior));
    }

#endif

#if NET35 || NET40

    public static Task OpenAsync(this DbConnection connection)
    {
        return OpenAsyncInternal(connection);
    }

#endif

    internal static Task OpenAsyncInternal(this DbConnection connection)
    {
        return DapperTask.Run(null, connection.Open);
    }

    /// <summary>
    ///     Checks if the table exists.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <returns><c>true</c> if Table Exists, <c>false</c> otherwise.</returns>
    /// <exception cref="ArgumentException">connection</exception>
    /// <exception cref="ApplicationException">
    ///     Failed to spot which column holds the names of the tables in the
    ///     dictionary-table of the DB
    /// </exception>
    public static bool TableExists(this DbConnection connection, string tableName)
    {
        return DapperTask.Run(null, () => connection.TableExistsAsync(tableName)).Result;
    }

    /// <summary>
    /// Tables the exists asynchronous.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">connection</exception>
    /// <exception cref="ApplicationException">Failed to spot which column holds the names of the tables in the dictionary-table of the DB</exception>
    public static async Task<bool> TableExistsAsync(this DbConnection connection, string tableName)
    {
        return await ExistsUtility.TableExistsAsync(connection, tableName);
    }

    /// <summary>
    /// Finds the connection.
    /// </summary>
    /// <param name="commandBehaviorContainer">The command behavior container.</param>
    /// <param name="connection">The connection.</param>
    /// <param name="keyValuePair">The key value pair.</param>
    /// <param name="tuple">The tuple.</param>
    /// <returns></returns>
    private static bool FindConnection(CommandBehaviorContainer commandBehaviorContainer, DbConnection connection,
        ref KeyValuePair<string, List<Tuple>> keyValuePair, ref Tuple? tuple)
    {
        var valuePair = keyValuePair;
        var tempTuple = tuple;
        keyValuePair = commandBehaviorContainer.Connections.FirstOrDefault(c =>
        {
            valuePair = c;
            tempTuple = valuePair.Value.FirstOrDefault(t => t.Item1 == connection);
            return tempTuple != null;
        });
        keyValuePair = valuePair;
        tuple = tempTuple;
        return tuple != null;
    }
}