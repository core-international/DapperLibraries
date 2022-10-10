using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Context.Operate;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveTableInChunksExtension
{
    /// <summary>
    /// Saves the table in chunks asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task SaveTableInChunksWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var connection = dapperContext.CreateConnection(connectionStringName);
        await connection.OpenAsync();
        await dapperContext.SaveTableInChunksWithConnectionAsync(connection, dataTable, batchSize, progressNotifier);

        connection.Close();
    }

    /// <summary>
    /// Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunks(this DapperContext dapperContext, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveTableInChunksWithConnection(dapperContext.ConnectionStringToRead, dataTable, batchSize, progressNotifier);
    }

    /// <summary>
    /// Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunksWithConnection(this DapperContext dapperContext,
        DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveTableInChunksWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable, batchSize,
            progressNotifier).Wait();
    }
}