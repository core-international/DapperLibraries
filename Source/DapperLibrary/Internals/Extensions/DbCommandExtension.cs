using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Properties;
using DapperLibrary.Tasks;
using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.DbContexts.Model;
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary;

internal static class DbCommandExtension
{

#if NET35 || NET45 || NET461
    public static async Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand, IRunner? dapperTask,
        bool pauseExecute = false)
    {
        T? executeScalarAsync = default;
        if (!pauseExecute)
        {
            var task = (dapperTask ?? Runner.Instance).ExecuteAsync(() =>
            {
                executeScalarAsync =
                (T)dbCommand.ExecuteScalar();
            });
            await task;
        }
        return executeScalarAsync ?? default;
    }

#endif

#if NET35 || NET40
    public static async Task<DbDataReader?> ExecuteReaderAsync(this DbCommand dbCommand,
        CommandBehavior commandBehavior, IRunner? dapperTask, bool pauseExecute = false)
    {
        var connection = dbCommand.Connection;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsyncInternal(dapperTask);
        }

        if (pauseExecute)
        {
            return null;
        }
        var task = (dapperTask ?? Runner.Instance).ExecuteAsync(() =>
            dbCommand.ExecuteReader(commandBehavior));
        return await task;
    }

#endif

    public static int? CreateDataTable(this DbCommand dbCommand, DataTable? dataTable,
        int primaryKeySize, DatabaseModel databaseModel, bool pauseExecute, IRunner? dapperTask,
        ILogger? logger)
    {
        var instance = dapperTask ?? Runner.Instance;
        using var blockingCall = BlockingCall.Enter();
        var runAsync = instance.ExecuteAsync(() => dbCommand.CreateDataTableAsync(dataTable,
            primaryKeySize, databaseModel, pauseExecute, instance, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<int?> CreateDataTableAsync(this DbCommand dbCommand, DataTable? dataTable,
        int primaryKeySize, IDatabaseModel databaseModel, bool pauseExecute, IRunner? dapperTask,
        ILogger? logger)
    {
        var createTableSql = databaseModel.GetCreateTableSql(dataTable, primaryKeySize);
        var connection = dbCommand.Connection;
        var notOpen = connection.State != ConnectionState.Open;
        if (notOpen)
        {
            await connection.OpenAsyncInternal(dapperTask);
        }

        dbCommand.CommandText = createTableSql;

        var r = pauseExecute ? 0 : await dbCommand.ExecuteNonQueryAsync(
#if NET35 || NET40
            dapperTask
#endif
        );
        var tableName = dataTable?.TableName;
        if (tableName != null)
        {
            CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{tableName}");
            CacheUtility.Instance.RemoveValueFromCacheContaining(tableName,
                dbCommand.Connection.ConnectionString);
        }

        CacheUtility.Instance.RemoveValueFromCache("Tables");
        CacheUtility.RemoveSchemaListingsFromCache();
        if (notOpen)
        {
            try
            {
                connection.CloseConnection();
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Failed to close the database connection after creating table {TableName}.",
                    tableName);
            }
        }

        return r;
    }

    public static int? EmptyDataTable(this DbCommand dbCommand, DatabaseModel databaseModel,
        ParameterModel parameterModel, string tableName, string where, bool pauseExecute, IRunner? dapperTask,
        params object?[] values)
    {
        var instance = dapperTask ?? Runner.Instance;
        using var blockingCall = BlockingCall.Enter();
        var runAsync = instance.ExecuteAsync(() => dbCommand.EmptyDataTableAsync(databaseModel,
            parameterModel, tableName, where, pauseExecute, instance, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<int?> EmptyDataTableAsync(this DbCommand dbCommand, IDatabaseModel databaseModel,
        ParameterModel parameterModel, string tableName, string where, bool pauseExecute, IRunner? dapperTask,
        params object?[] values)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        dbCommand.CommandText = $"delete from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
        dbCommand.PrepareCommandParameters(databaseModel, parameterModel, dbCommand.CommandText, values);
        try
        {
            if (databaseModel.DumpCommand)
            {
                databaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            if (!pauseExecute)
            {
                await dbCommand.ExecuteNonQueryAsync(
#if NET35 || NET40
                    dapperTask
#endif
                );
                if (values != null)
                {
                    databaseModel.SetOutputParameterValues(values!, dbCommand);
                }
            }
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
        }

        return null;
    }

    extension(DbCommand dbCommand)
    {
        public Task<int?> ExecuteNonQueryAsync(IRunner? dapperTask, bool pauseExecute = false)
        {
            return pauseExecute ? ((int?)null).FromResult() : (dapperTask ?? Runner.Instance).ExecuteAsync(() =>
                (int?)dbCommand.ExecuteNonQuery());
        }

        public Task<DbDataReader?> ExecuteReaderAsync(IRunner? dapperTask, CommandBehavior commandBehavior, bool pauseExecute = false)
        {
            return (dapperTask ?? Runner.Instance).ExecuteAsync(() => pauseExecute ? null :
                dbCommand.ExecuteReader(commandBehavior));
        }

        public string PrepareCommandParameters(IDatabaseModel databaseModel, ParameterModel parameterModel,
            string? commandText, object?[]? values)
        {
            return parameterModel.PrepareCommandParameters.Invoke(databaseModel, dbCommand, commandText ??
                string.Empty, values);
        }
    }

#if NET40 || NETSTANDARD
    public static Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand, IRunner? dapperTask, 
        bool pauseExecute = false)
    {
        return (dapperTask ?? Runner.Instance).ExecuteAsync(new ExecuteContainer<T>(pauseExecute, 
            dbCommand).ExecuteFunction);
    }

    private class ExecuteContainer<T>(bool pauseExecute, DbCommand dbCommand)
    {
        public T? ExecuteFunction()
        {
            var executeScalar = pauseExecute ? null : dbCommand.ExecuteScalar();
            return (T?)(executeScalar == DBNull.Value || executeScalar == null ? default(T) : executeScalar);
        }
    }
#endif

    extension(DbCommand? dbCommand)
    {
        public string DumpCommand()
        {
            return dbCommand.DumpCommand(false);
        }

        public string DumpErrorInCommand()
        {
            return dbCommand.DumpCommand(true);
        }

        private string DumpCommand(bool addError)
        {
            if (dbCommand != null)
            {
                string? commandText = null;
                dbCommand.Parameters.Cast<DbParameter>().OrderByDescending(p =>
                    p.ParameterName.Length).ForEach(p =>
                {
                    commandText ??= dbCommand.CommandText ?? string.Empty;
                    string? value;
                    if (p.Value is string s)
                    {
                        value = $"'{s}'";
                    }
                    else
                    {
                        if (p.Value is DateTime d)
                        {
                            value = $"'{d.ToIso8601()}'";
                        }
                        else
                        {
                            value = p.Value?.ToString() ?? "NULL";
                        }
                    }

                    commandText = commandText.Replace(p.ParameterName, value);
                });
                if (addError)
                {
                    commandText = string.Format(Resources.DbCommandExtension_DumpCommand_Error, commandText);
                }
                return commandText ?? string.Empty;
            }

            return string.Empty;
        }
    }
}