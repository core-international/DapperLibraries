using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Data.Context;

public static partial class SaveDataTableInChunksExtension
{
    public static int ChunkSize { get; set; } = 100;

    public static int SaveDataTableInChunksWithConnection(this IDapperContext context,
        string connectionStringName, DataTable? dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.SaveDataTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier));
        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<int> SaveDataTableInChunksWithConnectionAsync(this IDapperContext dapperContext,
        string connectionStringName, DataTable? dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.SaveTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier);
    }
}