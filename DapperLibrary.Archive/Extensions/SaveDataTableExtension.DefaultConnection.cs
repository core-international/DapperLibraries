using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Archive.Extensions;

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
    /// <param name="table">The table.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataTable(this DapperContext dapperContext, DataTable table, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnection(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier, addDateSuffix);
    }

    /// <summary>
    ///     Saves the data table asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns>Task&lt;System.Int32&gt;.</returns>
    public static Task<int> SaveDataTableAsync(this DapperContext dapperContext, DataTable table,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier, addDateSuffix);
    }
}