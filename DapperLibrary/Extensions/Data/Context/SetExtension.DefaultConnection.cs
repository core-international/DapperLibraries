using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Context.Operate;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     SetExtension class.
/// </summary>
public static partial class SetExtension
{

    /// <summary>
    ///     Creates the data table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static void CreateDataTableIfNotExists(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        dapperContext.CreateDataTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, logger);
    }

    /// <summary>
    ///     Creates the data table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static async Task CreateDataTableIfNotExistsAsync(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        if (!dbConnection.TableExists(dataTable.TableName))
        {
            await dbConnection.CreateCommand().CreateDataTableAsync(dataTable, primaryKeySize, logger);
        }

        dbConnection.Close();
    }

    /// <summary>
    /// Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTable(this DapperContext dapperContext,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        CreateOrEmptyDatabaseTableWithConnection(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, tableArchiver, archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier);
    }

    /// <summary>
    /// Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> empty table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTable(this DapperContext dapperContext,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyDatabaseTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, tableArchiver,
            archiveSetting, primaryKeySize, emptyTable, where, values, logger, progressNotifier);
    }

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
    /// <returns></returns>
    public static int CreateOrEmptyOriginalAndSaveDataTable(this DapperContext dapperContext,
        DataTable table,
        ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(dapperContext.ConnectionStringToRead,
            table, conflictOption, archiveSetting,
            primaryKeySize, emptyTable, logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
    }

    /// <summary>
    /// Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int CreateOrEmptyOriginalAndSaveDataTable(this DapperContext dapperContext,
        DataTable table,
        ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(table, dapperContext.ConnectionStringToRead, conflictOption,
            archiveSetting, primaryKeySize, emptyTable, where, values, logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
    }

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="dataTable">The loaded table.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>IDbCommand.</returns>
    public static IDbCommand CreateTableIfNotExists(this DapperContext dapperContext,
        string tableName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        return dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, tableName, primaryKeySize, logger);
    }

    /// <summary>
    ///     Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableRow">The loaded entity table row.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowByPrimaryKey(this DapperContext dapperContext, DataRow tableRow,
        IProgressNotifier progressNotifier)
    {
        dapperContext.DeleteRowByPrimaryKeyWithConnection(tableRow, dapperContext.ConnectionStringToRead,
            progressNotifier);
    }

    /// <summary>
    ///     Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static int DeleteRowsByPrimaryKeys(this DapperContext dapperContext,
        DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.DeleteRowsByPrimaryKeysWithConnection(dapperContext.ConnectionStringToRead,
            dataTable, progressNotifier);
    }

    /// <summary>
    ///     Initializes the data adapter.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="overwriteChanges">The overwrite changes.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns></returns>
    public static DbDataAdapter InitializeDataAdapter(this DapperContext dapperContext,
        DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.InitializeDataAdapterWithConnection(dapperContext.ConnectionStringToRead,
            dataTable, overwriteChanges, rowUpdatedHandler);
    }

    /// <summary>
    ///     Executes the non query.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Int32.</returns>
    public static int SetData(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.SetDataWithConnection(dapperContext.ConnectionStringToRead,
            commandText, values);
    }
}