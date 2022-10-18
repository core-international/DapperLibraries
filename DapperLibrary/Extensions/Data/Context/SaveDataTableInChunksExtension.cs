using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveDataTableInChunksExtension
{
    /// <summary>
    ///     Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveDataTableInChunks(this DapperContext dapperContext, DataTable dataTable, int batchSize,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveDataTableInChunksWithConnection(dapperContext.ConnectionStringToRead, dataTable, batchSize,
            progressNotifier);
    }

    /// <summary>
    ///     Saves the table in chunks asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <returns>Task.</returns>
    public static Task SaveDataTableInChunksAsync(this DapperContext dapperContext, DataTable dataTable, int batchSize,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.SaveDataTableInChunksWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable,
            batchSize, progressNotifier);
    }
}