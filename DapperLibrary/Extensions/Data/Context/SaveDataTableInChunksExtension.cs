using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveDataTableInChunksExtension
{
    public static void SaveDataTableInChunks(this DapperContext dapperContext, DataTable dataTable, int batchSize,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveDataTableInChunksWithConnection(dapperContext.ConnectionStringToRead, dataTable, batchSize,
            progressNotifier);
    }

    public static Task SaveDataTableInChunksAsync(this DapperContext dapperContext, DataTable dataTable, int batchSize,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.SaveDataTableInChunksWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            batchSize, progressNotifier);
    }
}