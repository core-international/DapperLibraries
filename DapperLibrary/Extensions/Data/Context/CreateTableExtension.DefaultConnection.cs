using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableExtension
{
    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> add date suffix.</param>
    /// <returns>System.Int32.</returns>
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

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> cleans the table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyTable(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable,
            logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="dataTable">The loaded table.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DbCommand.</returns>
    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this DapperContext dapperContext,
        string tableName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize,dapperContext.DatabaseModel, logger);
        return command;
    }

    /// <summary>
    ///     Drops the table if exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static string DropTableIfExists(this DapperContext dapperContext,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger);
    }

    /// <summary>
    ///     Drops the table if exists asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static Task DropTableIfExistsAsync(this DapperContext dapperContext,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            logger);
    }

    /// <summary>
    ///     Drops the table if exists with connection.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static string DropTableIfExistsWithConnection(this DapperContext context, DataTable dataTable,
        ILogger? logger = null)
    {
        Task<string> returnValue = string.Empty.FromResult();
        context.Run(() => returnValue=context.DropTableIfExistsWithConnectionAsync(context.ConnectionStringToRead, dataTable, logger)).Wait();
        return returnValue.Result;
    }

    /// <summary>
    ///     Drops the table if exists with connection asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static async Task DropTableIfExistsWithConnectionAsync(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger = null)
    {
        try
        {
            var connection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
            if (await connection.TableExistsAsync(dataTable.TableName))
            {
                dapperContext.SetData($"drop table {dapperContext.EncloseInIdentifiers(dataTable.TableName)}");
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
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }
        }
    }
}