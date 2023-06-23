using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveDataTableInChunksExtension
{
    public static int ChunkSize { get; set; } = 100;

    public static void SaveDataTableInChunksWithConnection(this DapperContext context,
        string connectionStringName, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        context.RunAsync(() => context.SaveDataTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier)).WaitForTask();
    }

    public static async Task SaveDataTableInChunksWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        await dapperContext.SaveTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier);
    }
}