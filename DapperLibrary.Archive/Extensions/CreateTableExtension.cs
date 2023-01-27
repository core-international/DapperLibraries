using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class CreateTableExtension
{
    /// <summary>
    ///     Creates the or empty database table with connection.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext context,
        string connectionStringName, DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return context.Run(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName, table,
            conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger,
            progressNotifier, rowPreProcessor, addDateSuffix)).Result;
    }

}