using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary.Internals.Extensions;

internal static class DbConnectionExtension
{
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

    public static DbCommand CreateTableIfNotExists(this DbConnection dbConnection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, DatabaseModel databaseModel, bool pauseExecute, ILogger? logger = null)
    {
        return DapperTask.RunAsync(null, () => dbConnection.CreateTableIfNotExistsAsync(loadedEntityTable, tableName, primaryKeySize, databaseModel, pauseExecute, logger)).WaitForTask();
    }

    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this DbConnection connection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, DatabaseModel databaseModel, bool pauseExecute,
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

            if (!pauseExecute)
            {
                await dbCommand.ExecuteNonQueryAsync();
            }
            CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{dataTable.TableName}");
            CacheUtility.Instance.RemoveValueFromCache("Tables");
            if (isClosed)
            {
                connection.CloseConnection();
            }
        }

        return dbCommand;
    }

    public static async Task<(DbDataReader?, string)> ExecuteReaderAsync(this DbConnection connection, string commandText, bool pauseExecution)
    {
        var dbCommand = connection.CreateCommand();
        dbCommand.CommandText = commandText;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsyncInternal();
        }

        return (await DapperTask.RunAsync(null, () => pauseExecution ? null : dbCommand.ExecuteReader(CommandBehaviorContainer.Instance.CommandBehavior)), dbCommand.CommandText);
    }


#if NET35 || NET40

    public static Task OpenAsync(this DbConnection connection)
    {
        return OpenAsyncInternal(connection);
    }

#endif

    internal static Task OpenAsyncInternal(this DbConnection connection)
    {
        return DapperTask.RunAsync(null, connection.Open);
    }

    public static bool TableExists(this DbConnection connection, string tableName)
    {
        return DapperTask.RunAsync(null, () => connection.TableExistsAsync(tableName)).WaitForTask();
    }

    public static async Task<bool> TableExistsAsync(this DbConnection connection, string tableName)
    {
        return await ExistsUtility.TableExistsAsync(connection, tableName);
    }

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