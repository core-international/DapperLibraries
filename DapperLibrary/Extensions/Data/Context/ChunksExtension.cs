using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data.Conversion;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Data.Context;

public static class ChunksExension
{
    public static async Task<int> SaveDataTableInChunksAsync(this IDapperContext dapperContext, DataTable? dataTable, int batchSize, EventHandler<ValueEventArgs<int>>? chunkProgressHandler,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var dataTables = dataTable.ToChunks(batchSize, false);
        int n = 0;
        for (var index = 0; index < dataTables.Count; index++)
        {
            var table = dataTables[index];
            n += await dapperContext.SaveDataTableAsync(table,
                logger, progressNotifier , logSavedRows, conflictOption, rowUpdatedHandler);
            chunkProgressHandler?.Invoke(typeof(ChunksExension), new ValueEventArgs<int>(index));
        }
        return n;
    }

    public static int SaveDataTableInChunks(this IDapperContext dapperContext, DataTable? dataTable, int batchSize, EventHandler<ValueEventArgs<int>>? chunkProgressHandler,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var runAsync = SaveDataTableInChunksAsync(dapperContext, dataTable, batchSize, chunkProgressHandler,
            logger, progressNotifier, logSavedRows, conflictOption, rowUpdatedHandler);
        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }
}