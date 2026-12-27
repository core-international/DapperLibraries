using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts;

public static partial class ChunksExension
{
    extension(ICustomConnection customConnection)
    {
        public int SaveDataTableInChunks(DataTable? dataTable, int batchSize,
            EventHandler<ValueEventArgs<int>>? chunkProgressHandler = null, bool logSavedRows = false,
            ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
            EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = SaveDataTableInChunksAsync(customConnection, dataTable, batchSize,
                chunkProgressHandler, logSavedRows, conflictOption,
                rowUpdatedHandler);
            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<int> SaveDataTableInChunksAsync(DataTable? dataTable, int batchSize,
            EventHandler<ValueEventArgs<int>>? chunkProgressHandler = null, bool logSavedRows = false,
            ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
            EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
        {
            var dataTables = dataTable.ToChunks(batchSize, false);
            var n = 0;
            for (var index = 0; index < dataTables.Count; index++)
            {
                var table = dataTables[index];
                n += await ((DapperContext)customConnection.Context).ConnectionOperations.SaveDataTableAsync(customConnection.ConnectionStringName,table, 
                    logSavedRows, conflictOption, rowUpdatedHandler);
                chunkProgressHandler?.Invoke(typeof(ChunksExension), new ValueEventArgs<int>(index));
            }

            return n;
        }
    }
}