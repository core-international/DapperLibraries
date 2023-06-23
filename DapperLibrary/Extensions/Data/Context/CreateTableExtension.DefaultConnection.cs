using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableExtension
{
    public static int CreateOrEmptyOriginalAndSaveDataTable(this DapperContext dapperContext, DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(
            dapperContext.ConnectionStringToRead, table,
            conflictOption, primaryKeySize, emptyTable, logger, progressNotifier, rowPreProcessor,
            addDateSuffix);
    }

    public static void CreateOrEmptyTable(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable,
            logger, progressNotifier);
    }

    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this DapperContext dapperContext,
        string tableName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize,dapperContext.DatabaseModel, dapperContext.PauseExecution, logger);
        return command;
    }

    public static string DropTableIfExists(this DapperContext dapperContext,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger);
    }

    public static string DropTableIfExists(this DapperContext dapperContext,
        string tableName, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(dapperContext.ConnectionStringToRead, tableName, logger);
    }

    public static Task DropTableIfExistsAsync(this DapperContext dapperContext,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            logger);
    }

    public static string DropTableIfExistsWithConnection(this DapperContext context, DataTable dataTable,
        ILogger? logger = null)
    {
        Task<string> returnValue = string.Empty.FromResult();
        context.RunAsync(() => returnValue=context.DropTableIfExistsWithConnectionAsync(context.ConnectionStringToRead, dataTable, logger)).WaitForTask();
        return returnValue.WaitForTask();
    }

    public static async Task DropTableIfExistsWithConnectionAsync(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger = null)
    {
        try
        {
            var connection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
            if (await connection.TableExistsAsync(dataTable.TableName))
            {
                await dapperContext.SetDataAsync($"drop table {dapperContext.EncloseInIdentifiers(dataTable.TableName)}");
            }

            CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{dataTable.TableName}");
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
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;
        }
    }
}