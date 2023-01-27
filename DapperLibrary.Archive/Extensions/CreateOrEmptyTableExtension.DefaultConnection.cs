using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class CreateOrEmptyTableExtension
{
    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyTable(this DapperContext dapperContext, DataTable dataTable, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        CreateOrEmptyTableWithConnection(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> empty table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyTable(this DapperContext dapperContext, DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the or empty table asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <returns>Task.</returns>
    public static Task CreateOrEmptyTableAsync(this DapperContext dapperContext, DataTable dataTable, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return CreateOrEmptyTableWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the or empty table asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <returns>Task.</returns>
    public static Task CreateOrEmptyTableAsync(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier);
    }
}