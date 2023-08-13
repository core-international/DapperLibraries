using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data.Conversion;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Data.Context;

internal static class SaveTableInChunksUsingConnectionExtension
{
    public static int SaveTableInChunksWithConnection(this IDapperContext context,
        DataTable? dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.SaveTableInChunksWithConnectionAsync(context.ConnectionStringToRead, dataTable, batchSize, progressNotifier));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static int SaveTableInChunksWithConnection(this IDapperContext context, string connectionStringName,
        DataTable? dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.SaveTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<int> SaveTableInChunksWithConnectionAsync(this IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        int n = 0;
        var chunks = dataTable.ToChunks(batchSize);
        for (var index = 0; index < chunks.Count; index++)
        {
            progressNotifier?.SetProgress(index + 1, chunks.Count);
            n+=await context.SaveDataTableAsync(connectionStringName, chunks[index]);
        }

        return n;
    }
}