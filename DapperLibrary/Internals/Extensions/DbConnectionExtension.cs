using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary;

internal static class DbConnectionExtension
{
    public static void CloseConnection(this DbConnection connection)
    {
        connection.Close();
        KeyValuePair<string, List<Tuple>> keyValuePair = default;
        Tuple? tuple = null;
        var dapperContext = DapperContext.Instances.FirstOrDefault(context => FindConnection(((IDapperContextInternal)context).CommandBehaviorHelper!, connection, ref keyValuePair, ref tuple));
        if (dapperContext != null)
        {
            keyValuePair.Value.Remove(tuple!);
        }
    }

    public static DbCommand CreateTableIfNotExists(this DbConnection dbConnection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, DatabaseModel databaseModel, bool pauseExecute, IRunner? dapperTask = null, DbTransaction? transaction = null, ILogger? logger = null)
    {
        dapperTask ??= Runner.Instance;
        var runAsync = dapperTask.ExecuteAsync(() => dbConnection.CreateTableIfNotExistsAsync(loadedEntityTable, tableName, primaryKeySize, databaseModel, pauseExecute, dapperTask, transaction, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this DbConnection connection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, IDatabaseModel databaseModel, bool pauseExecute, IRunner? dapperTask, DbTransaction? transaction = null,
        ILogger? logger = null)
    {
        var dbCommand = connection.CreateCommand();
        dbCommand.Transaction = transaction;
        if (!await connection.TableExistsAsync(tableName, dapperTask))
        {
            var dataTable = loadedEntityTable.Clone();
            dataTable.TableName = tableName;
            dbCommand.CommandText = databaseModel.GetCreateTableSql(dataTable, primaryKeySize, 14, 2, logger);
            var isClosed = connection.State != ConnectionState.Open;
            if (isClosed)
            {
                await connection.OpenAsyncInternal(dapperTask);
            }

            if (!pauseExecute)
            {
                await dbCommand.ExecuteNonQueryAsync(
#if NET35 || NET40
                    dapperTask
#endif
                );
            }

            var name = dataTable.TableName;
            if (name != null)
            {
                CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{name}");
                var connectionString = dbCommand.Connection?.ConnectionString;
                if (connectionString != null)
                {
                    CacheUtility.Instance.RemoveValueFromCacheContaining(name, connectionString);
                }
            }

            CacheUtility.Instance.RemoveValueFromCache("Tables");
            if (isClosed)
            {
                connection.CloseConnection();
            }
        }

        return dbCommand;
    }

    public static async Task<(DbDataReader? Reader, string SqlStatement)> ExecuteReaderAsync(this DbConnection connection, string commandText, bool pauseExecution, IRunner? dapperTask, DbTransaction? transaction = null)
    {
        var dbCommand = connection.CreateCommand();
        dbCommand.Transaction = transaction;
        dbCommand.CommandText = commandText;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsyncInternal(dapperTask);
        }

        return (await (dapperTask ?? Runner.Instance).ExecuteAsync(() => pauseExecution ? null : dbCommand.ExecuteReader(CommandBehaviorHandler.Instance.CommandBehavior)), dbCommand.CommandText);
    }


#if NET35 || NET40

    public static Task OpenAsync(this DbConnection connection, IRunner? dapperTask)
    {
        return OpenAsyncInternal(connection, dapperTask);
    }

#endif

    internal static Task OpenAsyncInternal(this DbConnection connection, IRunner? dapperTask)
    {
#if NET35 || NET40
        return (dapperTask ?? Runner.Instance).ExecuteAsync(connection.Open);
#else
		return connection.OpenAsync();
#endif
    }

    public static async Task<bool> TableExistsAsync(this DbConnection connection, string tableName, IRunner? dapperTask)
    {
        return await ExistsUtility.TableExistsAsync(connection, tableName, dapperTask);
    }

    private static bool FindConnection(CommandBehaviorHandler commandBehaviorHelper, DbConnection connection,
        ref KeyValuePair<string, List<Tuple>> keyValuePair, ref Tuple? tuple)
    {
        var valuePair = keyValuePair;
        var tempTuple = tuple;
        keyValuePair = commandBehaviorHelper.Connections.FirstOrDefault(c =>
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