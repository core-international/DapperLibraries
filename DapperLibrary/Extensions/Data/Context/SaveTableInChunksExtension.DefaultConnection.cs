using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveTableInChunksExtension
{
    /// <summary>
    /// Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunksWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier).Wait();
    }
}