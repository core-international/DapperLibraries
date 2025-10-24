using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using DapperLibrary.Statements;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive;

public static partial class CreateOrEmptyTableExtension
{
    public static string CreateOrEmptyTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return context.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
#if NETFRAMEWORK
            new object[0],
#else
            System.Array.Empty<object>(),
#endif
            archiveSetting, tableArchiver, logger, progressNotifier);
    }

    public static string CreateOrEmptyTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<string> CreateOrEmptyTableWithConnectionAsync(this DapperContext context, string connectionStringName,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return await context.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            System.Array.Empty<object>(),
#endif
            archiveSetting, tableArchiver, logger, progressNotifier);
    }

    public static async Task<string> CreateOrEmptyTableWithConnectionAsync(this DapperContext context, string connectionStringName,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.Transaction = context.Transaction;
        if (!await ExistsUtility.TableExistsAsync(dbConnection, dataTable?.TableName??string.Empty, context.Runner))
        {
            return await ExistsUtility.CreateDataTableAsync(dbCommand, dataTable, primaryKeySize, context.DatabaseModel, logger, context.PauseExecution, context.Runner);
        }

        if (emptyTable)
        {
            if (tableArchiver != null)
            {
                await tableArchiver.ArchiveOldTableAsync(context, connectionStringName, dataTable?.TableName??String.Empty,
                    archiveSetting, primaryKeySize, logger, progressNotifier);
            }

            return await ExistsUtility.EmptyDataTableAsync(dbCommand, context.DatabaseModel, context.ParameterModel, dataTable?.TableName??string.Empty, where, values, context.PauseExecution, null);
        }

        return string.Empty;
    }
}