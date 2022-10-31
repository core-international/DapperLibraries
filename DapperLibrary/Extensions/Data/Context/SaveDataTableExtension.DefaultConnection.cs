using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40 || NET5_0 || NET6_0
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     SaveExtension class
/// </summary>
public static partial
    class SaveDataTableExtension
{
    /// <summary>
    ///     Saves the data table.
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
        return dapperContext.SaveDataTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger,
            progressNotifier, logSavedRows, conflictOption,
            rowUpdatedHandler);
    }

    /// <summary>
    ///     Saves the data table.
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
        return dapperContext.SaveDataTableWithConnection(table, dapperContext.ConnectionStringToRead,
            tableArchiver, rowPreProcessor, archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier,
            addDateSuffix);
    }

    /// <summary>
    ///     Saves the data table asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="logSavedRows">if set to <c>true</c> [log saved rows].</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns>Task&lt;System.Int32&gt;.</returns>
    public static Task<int> SaveDataTableAsync(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable, logger,
            progressNotifier, logSavedRows, conflictOption,
            rowUpdatedHandler);
    }

    /// <summary>
    ///     Saves the data table asynchronous.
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
    /// <returns>Task&lt;System.Int32&gt;.</returns>
    public static Task<int> SaveDataTableAsync(this DapperContext dapperContext, DataTable table,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(table, dapperContext.ConnectionStringToRead,
            tableArchiver, rowPreProcessor, archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier,
            addDateSuffix);
    }
}