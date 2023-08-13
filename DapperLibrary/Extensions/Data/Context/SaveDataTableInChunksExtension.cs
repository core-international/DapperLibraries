using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Data.Context;

public static partial class SaveDataTableInChunksExtension
{
    public static void SaveDataTableInChunks(this IDapperContext dapperContext, DataTable? dataTable, int batchSize,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveDataTableInChunksWithConnection(dapperContext.ConnectionStringToRead, dataTable, batchSize,
            progressNotifier);
    }

    public static Task SaveDataTableInChunksAsync(this IDapperContext dapperContext, DataTable? dataTable, int batchSize,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.SaveDataTableInChunksWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            batchSize, progressNotifier);
    }
}