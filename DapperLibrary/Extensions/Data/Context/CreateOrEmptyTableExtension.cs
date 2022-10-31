#if NET35
using LoggerLibrary.Interfaces;
#else
using Microsoft.Extensions.Logging;
#endif
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Internals.Extensions.Access;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateOrEmptyTableExtension
{
    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(connectionStringName, dataTable, tableArchiver, archiveSetting,
            primaryKeySize, emptyTable, string.Empty,
#if NETFRAMEWORK
            new object[0],
#else
            System.Array.Empty<object>(),
#endif
            logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable, tableArchiver,
            archiveSetting,
            primaryKeySize, emptyTable, where, values, logger, progressNotifier).Wait();
    }

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        await dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable, tableArchiver,
            archiveSetting,
            primaryKeySize, emptyTable, string.Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            System.Array.Empty<object>(),
#endif
            logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> empty table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        var dbCommand = dbConnection.CreateCommand();
        if (!await dbConnection.TableExistsAsync(dataTable.TableName))
        {
            await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, logger);
        }
        else if (emptyTable)
        {
            if (tableArchiver != null)
            {
                await tableArchiver.ArchiveOldTableAsync(dapperContext, connectionStringName, dataTable.TableName,
                    archiveSetting, primaryKeySize, logger, progressNotifier);
            }

            await dbCommand.EmptyDataTableAsync(dapperContext.ParameterModel, dataTable.TableName, where, values);
        }
    }
}