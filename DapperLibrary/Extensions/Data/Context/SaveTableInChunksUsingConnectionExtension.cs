using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

internal static class SaveTableInChunksUsingConnectionExtension
{
    public static void SaveTableInChunksWithConnection(this DapperContext context,
        DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        context.RunAsync(() => context.SaveTableInChunksWithConnectionAsync(context.ConnectionStringToRead, dataTable, batchSize, progressNotifier)).WaitForTask();
    }

    public static void SaveTableInChunksWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        context.RunAsync(() => context.SaveTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier)).WaitForTask();
    }

    public static async Task SaveTableInChunksWithConnectionAsync(this DapperContext context,
        string connectionStringName,
        DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var chunks = dataTable.ToChunks(batchSize);
        for (var index = 0; index < chunks.Count; index++)
        {
            progressNotifier?.SetProgress(index + 1, chunks.Count);
            await context.SaveDataTableAsync(connectionStringName, chunks[index]);
        }
    }
}