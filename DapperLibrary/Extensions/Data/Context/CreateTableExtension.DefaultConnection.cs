using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Data.Context;

public static partial class CreateTableExtension
{
    public static int CreateOrEmptyOriginalAndSaveDataTable(this IDapperContext dapperContext, DataTable? table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(
            dapperContext.ConnectionStringToRead, table,
            conflictOption, primaryKeySize, emptyTable, logger, progressNotifier, rowPreProcessor,
            addDateSuffix);
    }

    public static void CreateOrEmptyTable(this IDapperContext dapperContext,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable,
            logger, progressNotifier);
    }

    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this IDapperContext context,
        string tableName,
        DataTable dataTable, int primaryKeySize, DbTransaction? transaction = null, ILogger? logger = null)
    {
        var dbConnection = context.CreateConnection(context.ConnectionStringToRead);
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize, context.DatabaseModel, context.PauseExecution, context.Runner, transaction, logger);
        return command;
    }

    public static string DropTableIfExists(this IDapperContext dapperContext,
        DataTable? dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger);
    }

    public static string? DropTableIfExists(this IDapperContext dapperContext,
        string tableName, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(dapperContext.ConnectionStringToRead, tableName, logger);
    }

    public static bool TableExists(this IDapperContext dapperContext,
        string tableName, ILogger? logger = null)
    {
        return dapperContext.TableExistsWithConnection(dapperContext.ConnectionStringToRead, tableName, logger);
    }

    public static Task<string> DropTableIfExistsAsync(this IDapperContext dapperContext,
        string dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            logger);
    }

    public static Task<string> DropTableIfExistsAsync(this IDapperContext dapperContext,
        DataTable? dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            logger);
    }

    public static Task<bool> TableExistsAsync(this IDapperContext dapperContext,
        string dataTable, ILogger? logger = null)
    {
        return dapperContext.TableExistsWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            logger);
    }

    public static string DropTableIfExistsWithConnection(this IDapperContext context, DataTable? dataTable,
        ILogger? logger = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.DropTableIfExistsWithConnectionAsync(context.ConnectionStringToRead, dataTable, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task DropTableIfExistsWithConnectionAsync(this IDapperContext context, DataTable dataTable,
        ILogger? logger = null)
    {
        try
        {
            var connection = context.CreateConnection(context.ConnectionStringToRead);
            var tableName = dataTable.TableName;
            if (await connection.TableExistsAsync(tableName, context.Runner))
            {
                await context.SetDataAsync($"drop table {context.EncloseInIdentifiers(tableName)}");
            }

            if (tableName != null)
            {
                CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{tableName}");
                CacheUtility.Instance.RemoveValueFromCacheContaining(tableName, context.ConnectionString.Current.ConnectionString);
            }

            CacheUtility.Instance.RemoveValueFromCache("Tables");
        }
        catch (Exception e)
        {
            logger?.LogError(
#if NET35
                e,
#else
                0,
#endif
                e.Message);
            var dapperContextException = new DapperContextException(e);
            if (context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            context.Exception = dapperContextException;
        }
    }
}