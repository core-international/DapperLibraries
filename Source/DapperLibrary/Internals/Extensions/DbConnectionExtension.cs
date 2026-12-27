using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Tasks;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data.Statements;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary;

internal static class DbConnectionExtension
{
    extension(DbConnection connection)
    {
        public void CloseConnection()
        {
            connection.Close();
            KeyValuePair<string, List<ConnectionWithDataReader>> keyValuePair = default;
            ConnectionWithDataReader? tuple = null;
            var dapperContext = DapperContextFactory.Instance.DapperContexts.FirstOrDefault(context => 
                FindConnection(((DapperContext)context).Behavior, connection, ref keyValuePair, ref tuple));
            if (dapperContext != null)
            {
                keyValuePair.Value.Remove(tuple!);
            }
        }

        public DbCommand? CreateTableIfNotExists(DataTable loadedEntityTable, string tableName, int primaryKeySize, DatabaseModel databaseModel,
            bool pauseExecute, int? commandTimeout, DbTransaction? transaction = null, IRunner? dapperTask = null)
        {
            dapperTask ??= Runner.Instance;
            using var blockingCall = BlockingCall.Enter();
            var runAsync = dapperTask.ExecuteAsync(() => 
                connection.CreateTableIfNotExistsAsync(loadedEntityTable, tableName, primaryKeySize,
                    databaseModel, pauseExecute, dapperTask, transaction, commandTimeout, databaseModel.Logger));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }
    }

    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this DbConnection connection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, IDatabaseModel databaseModel, 
        bool pauseExecute, IRunner? dapperTask, DbTransaction? transaction, int? commandTimeout,
        ILogger? logger)
    {
        var dbCommand = connection.CreateCommand();
        if (commandTimeout != null)
        {
            dbCommand.CommandTimeout = commandTimeout.Value;
        }

        dbCommand.Transaction = transaction;
        if (!await connection.TableExistsAsync(tableName, dapperTask))
        {
            var dataTable = loadedEntityTable.Clone();
            dataTable.TableName = tableName;
            dbCommand.CommandText = databaseModel.GetCreateTableSql(dataTable, primaryKeySize);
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
            CacheUtility.RemoveSchemaListingsFromCache();
            if (isClosed)
            {
                connection.CloseConnection();
            }
        }

        return dbCommand;
    }

    extension(DbConnection connection)
    {
        public async Task<(DbDataReader? Reader, string SqlStatement)> ExecuteReaderAsync(string commandText,
            bool pauseExecution, int? commandTimeout, IRunner? dapperTask, DbTransaction? transaction, CommandBehavior commandBehavior)
        {
            var dbCommand = connection.CreateCommand();
            if (commandTimeout != null)
            {
                dbCommand.CommandTimeout = commandTimeout.Value;
            }
            dbCommand.Transaction = transaction;
            dbCommand.CommandText = commandText;
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsyncInternal(dapperTask);
            }

            return (await (dapperTask ?? Runner.Instance).ExecuteAsync(() => 
                pauseExecution ? null : dbCommand.ExecuteReader(commandBehavior)), dbCommand.CommandText);
        }

        public Task OpenAsync(IRunner? dapperTask)
        {
            return OpenAsyncInternal(connection, dapperTask);
        }
    }

    internal static Task OpenAsyncInternal(this DbConnection connection, IRunner? dapperTask)
    {
#if NET35 || NET40
        return (dapperTask ?? Runner.Instance).ExecuteAsync(connection.Open);
#else
		return connection.OpenAsync();
#endif
    }

    private static bool FindConnection(Behavior behavior, DbConnection connection,
        ref KeyValuePair<string, List<ConnectionWithDataReader>> keyValuePair, ref ConnectionWithDataReader? tuple)
    {
        var valuePair = keyValuePair;
        var tempTuple = tuple;
        keyValuePair = behavior.Connections.FirstOrDefault(c =>
        {
            valuePair = c;
            tempTuple = valuePair.Value.FirstOrDefault(t => t.Connection == connection);
            return tempTuple != null;
        });
        keyValuePair = valuePair;
        tuple = tempTuple;
        return tuple != null;
    }
}