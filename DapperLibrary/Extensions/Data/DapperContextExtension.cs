using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40
using ILogger =Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data;

/// <summary>
/// DapperExtension class.
/// </summary>
public static class DapperContextExtension
{
    /// <summary>
    /// Creates the data table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static void CreateDataTableIfNotExists(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        dapperContext.CreateDataTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, logger);
    }

    /// <summary>
    /// Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> cleans the table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTable(this DapperContext dapperContext,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyDatabaseTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, tableArchiver, archiveSetting, primaryKeySize, emptyTable,
            logger, progressNotifier);
    }

    /// <summary>
    /// Creates the or empty original and save data table.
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
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(dapperContext.ConnectionStringToRead, table, conflictOption,
            archiveSetting,
            primaryKeySize, emptyTable, logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
    }

    /// <summary>
    /// Creates the table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="dataTable">The loaded table.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>IDbCommand.</returns>
    public static IDbCommand CreateTableIfNotExists(this DapperContext dapperContext, int primaryKeySize, string tableName,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.CreateTableIfNotExistsWithConnection(tableName, dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, logger);
    }

    /// <summary>
    /// Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableRow">The loaded entity table row.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowByPrimaryKey(this DapperContext dapperContext, DataRow tableRow,
        IProgressNotifier progressNotifier)
    {
        dapperContext.DeleteRowByPrimaryKeyWithConnection(dapperContext.ConnectionStringToRead, tableRow, progressNotifier);
    }

    /// <summary>
    /// Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowsByPrimaryKeys(this DapperContext dapperContext, DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.DeleteRowsByPrimaryKeysWithConnection(dapperContext.ConnectionStringToRead, dataTable, progressNotifier);
    }

    /// <summary>
    /// Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static IDataReader GetDataReader(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetDataReaderWithConnection(dapperContext.ConnectionStringToRead, commandText, values);
    }

    /// <summary>
    /// Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable GetDataTable(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetDataTableWithConnection(dapperContext.ConnectionStringToRead, commandText, values);
    }

    /// <summary>
    /// Gets a scalar value using the commandText.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
    public static T? GetScalar<T>(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetScalarWithConnection<T>(dapperContext.ConnectionStringToRead, commandText, values);
    }

    /// <summary>
    /// Gets the table columns from database.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>DataColumnCollection.</returns>
    public static DataColumnCollection GetTableColumnsFromDb(this DapperContext dapperContext,
        DataTable dataTable)
    {
        return dapperContext.GetTableColumnsFromDbWithConnection(dapperContext.ConnectionStringToRead, dataTable);
    }

    /// <summary>
    /// Initializes the data adapter.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="overwriteChanges">The overwrite changes.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns>DbDataAdapter.</returns>
    public static DbDataAdapter InitializeDataAdapter(this DapperContext dapperContext,
        DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.InitializeDataAdapterWithConnection(dapperContext.ConnectionStringToRead, dataTable, overwriteChanges, rowUpdatedHandler);
    }

    /// <summary>
    /// Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext dapperContext, DataTable dataTable, string where)
    {
        return LoadTable(dapperContext, dapperContext.ConnectionStringToRead, dataTable, where);
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName, params object[] values)
    {
        return context.LoadTable(context.ConnectionStringToRead, false, tableName, values);
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> [as inserted].</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName,
        bool asInserted, params object[] values)
    {
        return LoadTable(context, context.ConnectionStringToRead, tableName, asInserted, values);
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName,
        string where)
    {
        return LoadTable(context, context.ConnectionStringToRead, tableName, where);
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName,
        bool asInserted, string where, params object[] values)
    {
        return LoadTable(context, context.ConnectionStringToRead, tableName, asInserted, where, values);
    }

    /// <summary>
    /// Loads the table as inserted.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableAsInserted(this DapperContext context,
        string tableName, string where = "1=1")
    {
        return context.LoadTableAsInsertedWithConnection(context.ConnectionStringToRead, tableName, where);
    }

    /// <summary>
    /// Loads the table from select.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="select">The select.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableFromSelect(this DapperContext context, string select,
        params object[] values)
    {
        return context.LoadTableFromSelectWithConnection(context.ConnectionStringToRead, select, values);
    }

    /// <summary>
    /// Saves the data set.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> adds the date suffix.</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataSet(this DapperContext dapperContext, DataSet dataSet,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, ILogger logger, IProgressNotifier progressNotifier, bool emptyTable,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnection(dapperContext.ConnectionStringToRead, dataSet, tableArchiver, rowPreProcessor,
            archiveSetting, primaryKeySize, logger, progressNotifier, emptyTable, addDateSuffix);
    }

    /// <summary>
    /// Saves the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataTable(this DapperContext dapperContext, DataTable table,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnection(dapperContext.ConnectionStringToRead,
            table, tableArchiver, rowPreProcessor, archiveSetting, primaryKeySize, emptyTable, logger,
            progressNotifier, addDateSuffix);
    }

    /// <summary>
    /// Saves the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="logSavedRows">if set to <c>true</c> [log saved rows].</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataTable(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.SaveDataTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger, progressNotifier, logSavedRows, conflictOption,
            rowUpdatedHandler);
    }

    /// <summary>
    /// Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunks(this DapperContext dapperContext, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveTableInChunksWithConnection(dapperContext.ConnectionStringToRead, dataTable, batchSize, progressNotifier);
    }

}