using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data.Statements;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Extensions.Archive;

public static partial class CreateOrEmptyTableExtension
{
    public static string? CreateOrEmptyTable(this ICustomConnection customConnection,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, int chunkSize)
    {
        return CreateOrEmptyTable(customConnection, dataTable,
            primaryKeySize, emptyTable, string.Empty,
#if NETFRAMEWORK
            new object[0],
#else
            Array.Empty<object>(),
#endif
            archiveSetting, tableArchiver, chunkSize);
    }

    public static string? CreateOrEmptyTable(this ICustomConnection customConnection,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, string where, object[] values,
        ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize,
        IProgressNotifier? progressNotifier = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = customConnection.Context.Runner.ExecuteAsync(() => customConnection.CreateOrEmptyTableAsync(
            dataTable, primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, chunkSize, 
            progressNotifier));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<string> CreateOrEmptyTableAsync(this ICustomConnection customConnection,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, int chunkSize)
    {
#pragma warning disable CS8603
        return await customConnection.CreateOrEmptyTableAsync(dataTable,
            primaryKeySize, emptyTable, string.Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            Array.Empty<object>(),
#endif
            archiveSetting, tableArchiver, chunkSize);
#pragma warning restore CS8603
    }

    public static async Task<string> CreateOrEmptyTableAsync(this ICustomConnection customConnection,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, string where, object[] values,
        ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize,
        IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = customConnection.Context.CreateConnection(customConnection.ConnectionStringName);
        await dbConnection.OpenConnectionAsync(customConnection.Context.Runner);
        var dbCommand = dbConnection.CreateCommand();
        if (customConnection.Context.CommandTimeout != null)
        {
            dbCommand.CommandTimeout = customConnection.Context.CommandTimeout.Value;
        }
        dbCommand.Transaction = customConnection.Context.Transaction;
        if (!await dbConnection.TableExistsAsync(dataTable?.TableName??string.Empty, customConnection.Context.Runner))
        {
#pragma warning disable CS8603
            return await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, customConnection.Context.DatabaseModel, customConnection.Context.DatabaseModel.Logger, 
                customConnection.Context.PauseExecution, customConnection.Context.Runner);
#pragma warning restore CS8603
        }

        if (emptyTable)
        {
            if (tableArchiver != null)
            {
                await tableArchiver.ArchiveOldTableAsync(customConnection, dataTable?.TableName??String.Empty,
                    archiveSetting, primaryKeySize, chunkSize);
            }

#pragma warning disable CS8603
            return await dbCommand.EmptyDataTableAsync(customConnection.Context.DatabaseModel, customConnection.Context.ParameterModel, 
                dataTable?.TableName??string.Empty, where, values, customConnection.Context.PauseExecution, null);
#pragma warning restore CS8603
        }

        return string.Empty;
    }
}