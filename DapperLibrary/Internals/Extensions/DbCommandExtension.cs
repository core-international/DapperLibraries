using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Cache;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Model;
using DapperLibrary.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Internals.Extensions;

internal static class DbCommandExtension
{

#if NET35 || NET45 || NET461 || NET5_0 || NET6_0 || NET7_0
    public static async Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand, bool pauseExecute = false)
    {
        T? executeScalarAsync = default;
        if (!pauseExecute)
        {
            var task = DapperTask.RunAsync(null, () => { executeScalarAsync = (T)dbCommand.ExecuteScalar(); });
            await task;
        }
        return executeScalarAsync ?? default;
    }

#endif

#if NET35 || NET40
    public static async Task<DbDataReader?> ExecuteReaderAsync(this DbCommand dbCommand, CommandBehavior commandBehavior, bool pauseExecute = false)
    {
        var connection = dbCommand.Connection;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsyncInternal();
        }

        if (pauseExecute)
        {
            return null;
        }
        Task<DbDataReader> task = DapperTask.RunAsync(null, () => dbCommand.ExecuteReader(commandBehavior));
        return await task;
    }

#endif

    public static void CreateDataTable(this DbCommand dbCommand, DataTable dataTable,
        int primaryKeySize, DatabaseModel databaseModel, bool pauseExecute, ILogger? logger = null)
    {
        DapperTask.RunAsync(null, () => dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, databaseModel, pauseExecute, logger)).WaitForTask();
    }

    public static async Task<int?> CreateDataTableAsync(this DbCommand dbCommand, DataTable dataTable,
        int primaryKeySize, DatabaseModel databaseModel, bool pauseExecute, ILogger? logger = null)
    {
        var createTableSql = databaseModel.GetCreateTableSql(dataTable, primaryKeySize, logger);
        var connection = dbCommand.Connection;
        var notOpen = connection.State != ConnectionState.Open;
        if (notOpen)
        {
            await connection.OpenAsyncInternal();
        }

        dbCommand.CommandText = createTableSql;

        var r = pauseExecute ? 0 : await dbCommand.ExecuteNonQueryAsync();
        CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{dataTable.TableName}");
        CacheUtility.Instance.RemoveValueFromCache("Tables");
        if (notOpen)
        {
            connection.CloseConnection();
        }

        return r;
    }

    public static int? EmptyDataTable(this DbCommand dbCommand, DatabaseModel databaseModel, ParameterModel parameterModel, string tableName, string where, bool pauseExecute, params object[] values)
    {
        return DapperTask.RunAsync(null, () => dbCommand.EmptyDataTableAsync(databaseModel, parameterModel, tableName, where, pauseExecute, values)).WaitForTask();
    }

    public static async Task<int?> EmptyDataTableAsync(this DbCommand dbCommand, DatabaseModel databaseModel, ParameterModel parameterModel, string tableName, string where, bool pauseExecute,
        params object[] values)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        dbCommand.CommandText = $"delete from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
        dbCommand.PrepareCommandParameters(parameterModel, dbCommand.CommandText, values);
        try
        {
            if (databaseModel.DumpCommand)
            {
                databaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            if (!pauseExecute)
            {
                await dbCommand.ExecuteNonQueryAsync();
            }
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpCommand(), e);
        }

        return null;
    }

#if NET35 || NET40
    public static Task<int?> ExecuteNonQueryAsync(this DbCommand dbCommand, bool pauseExecute = false)
    {
        return pauseExecute ? ((int?)null).FromResult() : DapperTask.RunAsync(null, () => (int?)dbCommand.ExecuteNonQuery());
    }
#endif

#if NET35 || NET40
    public static Task<DbDataReader?> ExecuteReaderAsync(this DbCommand dbCommand, bool pauseExecute = false)
    {
        return DapperTask.RunAsync(null, () => pauseExecute ? null : dbCommand.ExecuteReader(CommandBehaviorContainer.Instance.CommandBehavior));
    }

#endif

#if NET40 || NETSTANDARD
    public static Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand, bool pauseExecute = false)
    {
        return DapperTask.RunAsync(null, () =>
        {
            object? executeScalar = pauseExecute ? null : dbCommand.ExecuteScalar();
            return (T?)(executeScalar == System.DBNull.Value ? default(T) : executeScalar);
        });
    }
#endif

    public static string PrepareCommandParameters(this DbCommand dbCommand, ParameterModel parameterModel, string commandText, object[] values)
    {
        return parameterModel.PrepareCommandParameters.Invoke(dbCommand, commandText, values);
    }

    public static string DumpCommand(this DbCommand? dbCommand)
    {
        if (dbCommand != null)
        {
            var commandText = dbCommand.CommandText;
            dbCommand.Parameters.Cast<DbParameter>().ForEach(p =>
            {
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
                        value = p.Value.ToString();
                    }
                }

                commandText = commandText.Replace(p.ParameterName, value);
            });
            return commandText;
        }

        return string.Empty;
    }
}