using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using System.Linq;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.Exceptions;
using static System.String;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableExtension
{
    public static void CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable,
            logger, progressNotifier);
    }

    public static int CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext context,
        string connectionStringName, DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return context.RunAsync(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName, table,
            conflictOption,
            primaryKeySize, emptyTable, logger, progressNotifier, rowPreProcessor,
            addDateSuffix)).WaitForTask();
    }

    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable table,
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

    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
        DataTable table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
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

    public static async Task<int?> CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        var dbCommand = dbConnection.CreateCommand();
        if (!await dbConnection.TableExistsAsync(dataTable.TableName))
        {
            return await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, dapperContext.DatabaseModel, dapperContext.PauseExecution, logger);
        }
        else if (emptyTable)
        {
            return await dbCommand.EmptyDataTableAsync(dapperContext.DatabaseModel, dapperContext.ParameterModel, dataTable.TableName, where, dapperContext.PauseExecution, values);
        }

        return null;
    }
    public static IDbCommand CreateTableIfNotExists(this DapperContext dapperContext,
        string tableName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        return dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable,
            tableName, primaryKeySize, logger);
    }

    public static DbCommand CreateTableIfNotExistsWithConnection(this DapperContext context,
        string connectionStringName,
        DataTable dataTable, string tableName,
        int primaryKeySize, ILogger? logger = null)
    {
        return context.RunAsync(() => context
            .CreateTableIfNotExistsWithConnectionAsync(connectionStringName, tableName, dataTable, primaryKeySize,
                logger)).WaitForTask();
    }

    public static async Task<DbCommand> CreateTableIfNotExistsWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, string tableName, DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize, dapperContext.DatabaseModel, dapperContext.PauseExecution, logger);
        return command;
    }

    public static string DropTableIfExists(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(connectionStringName, dataTable, logger);
    }

    public static Task DropTableIfExistsAsync(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnectionAsync(connectionStringName, dataTable, logger);
    }

    public static string DropTableIfExistsWithConnection(this DapperContext context, string connectionStringToRead,
        DataTable dataTable, ILogger? logger = null)
    {
        Task<string> returnValue = Empty.FromResult();
        context.RunAsync(() => returnValue = context.DropTableIfExistsWithConnectionAsync(connectionStringToRead, dataTable, logger)).WaitForTask();
        return returnValue.WaitForTask();
    }

    public static string DropTableIfExistsWithConnection(this DapperContext context, string connectionStringToRead,
        string tableName, ILogger? logger = null)
    {
        Task<string> returnValue = Empty.FromResult();
        context.RunAsync(() => returnValue = context.DropTableIfExistsWithConnectionAsync(connectionStringToRead, tableName, logger)).WaitForTask();
        return returnValue.WaitForTask();
    }

    public static async Task<string> DropTableIfExistsWithConnectionAsync(this DapperContext dapperContext,
        string dapperContextConnectionStringToRead, DataTable dataTable, ILogger? logger = null)
    {
        return await DropTableIfExistsWithConnectionAsync(dapperContext, dapperContextConnectionStringToRead, dataTable.TableName, logger);
    }

    public static async Task<string> DropTableIfExistsWithConnectionAsync(this DapperContext dapperContext, string dapperContextConnectionStringToRead, string tableName, ILogger? logger=null)
    {
        try
        {
            var connection = dapperContext.CreateConnection(dapperContextConnectionStringToRead);
            if (await connection.TableExistsAsync(tableName))
            {
                var commandText = $"drop table {dapperContext.EncloseInIdentifiers(tableName)}";
                await dapperContext.SetDataAsync(commandText);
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
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return Empty;
        }
    }
}