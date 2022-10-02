using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data;

/// <summary>
///     SetExtension class.
/// </summary>
public static class SetExtensionDefaultConnection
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
        dapperContext.CreateOrEmptyDatabaseTableWithConnection(dapperContext.ConnectionStringToRead,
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
            table, conflictOption, archiveSetting, primaryKeySize,
            emptyTable, logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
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
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(dapperContext.ConnectionStringToRead, table, conflictOption,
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
        return dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, tableName,
            dataTable, primaryKeySize, logger);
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
        dapperContext.DeleteRowByPrimaryKeyWithConnection(dapperContext.ConnectionStringToRead,
            tableRow, progressNotifier);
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

    /// <summary>
    /// Saves the changes in data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns></returns>
    public static int SaveChangesInDataTable(DapperContext dapperContext,
        ConflictOption conflictOption, ILogger? logger, IProgressNotifier? progressNotifier, DataTable dataTable)
    {
        return dapperContext.SaveChangesInDataTableWithConnection(dapperContext.ConnectionStringToRead, conflictOption, logger,
            progressNotifier, dataTable);
    }

}