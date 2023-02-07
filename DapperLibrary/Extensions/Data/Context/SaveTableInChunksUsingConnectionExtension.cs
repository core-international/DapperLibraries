using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

internal static class SaveTableInChunksUsingConnectionExtension
{
    /// <summary>
    ///     Saves the table in chunks.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunksWithConnection(this DapperContext context,
        DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        context.Run(() => context.SaveTableInChunksWithConnectionAsync(context.ConnectionStringToRead, dataTable, batchSize, progressNotifier)).Wait();
    }

    /// <summary>
    /// Saves the table in chunks with connection1.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunksWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        context.Run(() => context.SaveTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier)).Wait();
    }

    /// <summary>
    ///     Saves the table in chunks asynchronous.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName"></param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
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