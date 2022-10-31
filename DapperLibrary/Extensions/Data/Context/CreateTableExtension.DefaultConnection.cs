#if NET35
using LoggerLibrary.Interfaces;
#else
using Microsoft.Extensions.Logging;
#endif
using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals.Extensions.Access;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableExtension
{
    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> add date suffix.</param>
    /// <returns>System.Int32.</returns>
    public static int CreateOrEmptyOriginalAndSaveDataTable(this DapperContext dapperContext, DataTable table,
        ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(
            dapperContext.ConnectionStringToRead, table,
            conflictOption,
            archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier, tableArchiver, rowPreProcessor,
            addDateSuffix);
    }

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> cleans the table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyTable(this DapperContext dapperContext,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable,
            tableArchiver, archiveSetting, primaryKeySize, emptyTable,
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
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize, logger);
        return command;
    }

    /// <summary>
    ///     Drops the table if exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static void DropTableIfExists(this DapperContext dapperContext,
        DataTable dataTable, ILogger? logger = null)
    {
        dapperContext.DropTableIfExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger);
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
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static void DropTableIfExistsWithConnection(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger)
    {
        dapperContext.DropTableIfExistsWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable, logger)
            .Wait();
    }

    /// <summary>
    ///     Drops the table if exists with connection asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static async Task DropTableIfExistsWithConnectionAsync(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger)
    {
        try
        {
            var connection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
            if (await connection.TableExistsAsync(dataTable.TableName))
            {
                dapperContext.SetData($"drop table {dataTable.TableName.EncloseInIdentifiers()}");
            }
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
        }
    }
}