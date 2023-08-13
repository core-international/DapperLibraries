using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using DapperLibrary.Statements;
using Microsoft.Extensions.Logging;
using static System.String;

namespace DapperLibrary.Data.Context;

public static partial class CreateTableExtension
{
    public static void CreateOrEmptyDatabaseTableWithConnection(this IDapperContext dapperContext,
        string connectionStringName,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable,
            logger, progressNotifier);
    }

    public static int CreateOrEmptyOriginalAndSaveDataTableWithConnection(this IDapperContext context,
        string connectionStringName, DataTable? table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName, table,
            conflictOption,
            primaryKeySize, emptyTable, logger, progressNotifier, rowPreProcessor,
            addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this IDapperContext dapperContext,
        string connectionStringName,
        DataTable? table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName, conflictOption,
            primaryKeySize, emptyTable, Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            Array.Empty<object>(),
#endif
            logger, progressNotifier, rowPreProcessor, addDateSuffix);
    }

    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this IDapperContext dapperContext,
        DataTable? table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, string where, object?[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        if (addDateSuffix)
        {
            table.TableName += DateTime.Now.ToString("yyyyMMdd_hhmmss");
        }

        var dataTable = table.CloneWithName();
        var list = table.PrimaryKey.Select(p => p.ColumnName).ToList();
        dataTable.PrimaryKey = dataTable.Columns.Cast<DataColumn>().Where(c => list.Contains(c.ColumnName)).ToArray();
        dataTable.LoadTableAsInsert(table.ToDataReader());

        await dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable, 
            primaryKeySize, emptyTable, where, values, logger, progressNotifier);
        if (rowPreProcessor != null)
        {
            logger?.LogInformation($"Generating new UUIDs for table {dataTable.TableName}.");

            await rowPreProcessor.PreProcessBeforeSaveAsync(dataTable, dapperContext, connectionStringName, logger,
                progressNotifier);
        }

        var saveDataTable = await SaveChangesInDataTable.SaveChangesInDataTableAsync(dapperContext,
            connectionStringName, conflictOption,
            logger,
            progressNotifier, dataTable);

        return saveDataTable;
    }

    public static async Task<int?> CreateOrEmptyTableWithConnectionAsync(this IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, string where, object?[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.Transaction = context.Transaction;
        if (!await dbConnection.TableExistsAsync(dataTable.TableName, context.Runner))
        {
            return await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, context.DatabaseModel, context.PauseExecution, context.Runner, logger);
        }
        else if (emptyTable)
        {
            return await dbCommand.EmptyDataTableAsync(context.DatabaseModel, context.ParameterModel, dataTable.TableName, where, context.PauseExecution, context.Runner, values);
        }

        return null;
    }
    public static IDbCommand CreateTableIfNotExists(this IDapperContext dapperContext,
        string tableName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        return dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable,
            tableName, primaryKeySize, logger);
    }

    public static DbCommand CreateTableIfNotExistsWithConnection(this IDapperContext context,
        string connectionStringName,
        DataTable dataTable, string tableName,
        int primaryKeySize, ILogger? logger = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.CreateTableIfNotExistsWithConnectionAsync(
            connectionStringName, tableName, dataTable, primaryKeySize, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<DbCommand> CreateTableIfNotExistsWithConnectionAsync(this IDapperContext context,
        string connectionStringName, string tableName, DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize, context.DatabaseModel, context.PauseExecution, context.Runner, context.Transaction, logger);
        return command;
    }

    public static string DropTableIfExists(this IDapperContext dapperContext, string connectionStringName,
        DataTable? dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(connectionStringName, dataTable, logger);
    }

    public static Task DropTableIfExistsAsync(this IDapperContext dapperContext, string connectionStringName,
        DataTable? dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnectionAsync(connectionStringName, dataTable, logger);
    }

    public static string DropTableIfExistsWithConnection(this IDapperContext context, string connectionStringToRead,
        DataTable? dataTable, ILogger? logger = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.DropTableIfExistsWithConnectionAsync(connectionStringToRead, dataTable, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static string? DropTableIfExistsWithConnection(this IDapperContext context, string connectionStringToRead,
        string tableName, ILogger? logger = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.DropTableIfExistsWithConnectionAsync(connectionStringToRead, tableName, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static bool TableExistsWithConnection(this IDapperContext context, string connectionStringToRead,
        string tableName, ILogger? logger = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.TableExistsWithConnectionAsync(connectionStringToRead, tableName, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<string> DropTableIfExistsWithConnectionAsync(this IDapperContext context,
        string dapperContextConnectionStringToRead, DataTable? dataTable, ILogger? logger = null)
    {
        return await DropTableIfExistsWithConnectionAsync(context, dapperContextConnectionStringToRead, dataTable.TableName, logger);
    }

    public static async Task<bool> TableExistsWithConnectionAsync(this IDapperContext context,
        string dapperContextConnectionStringToRead, DataTable dataTable, ILogger? logger = null)
    {
        return await TableExistsWithConnectionAsync(context, dapperContextConnectionStringToRead, dataTable.TableName, logger);
    }

    public static async Task<string> DropTableIfExistsWithConnectionAsync(this IDapperContext context, string dapperContextConnectionStringToRead, string tableName, ILogger? logger = null)
    {
        try
        {
            var connection = context.CreateConnection(dapperContextConnectionStringToRead);
            if (await connection.TableExistsAsync(tableName, context.Runner))
            {
                var commandText = $"drop table {context.EncloseInIdentifiers(tableName)}";
                await context.SetDataAsync(commandText);
                CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{tableName}");
                CacheUtility.Instance.RemoveValueFromCache("Tables");
                return commandText;
            }

            return Empty;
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

            return Empty;
        }
    }

    public static async Task<bool> TableExistsWithConnectionAsync(this IDapperContext context, string dapperContextConnectionStringToRead, string tableName, ILogger? logger = null)
    {
        try
        {
            var connection = context.CreateConnection(dapperContextConnectionStringToRead);
            if (await connection.TableExistsAsync(tableName, context.Runner))
            {
                return true;
            }

            return false;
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

            return false;
        }
    }
}