using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context.Operate;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Internals.Extensions.Access;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveDataTableInChunksExtension
{
    /// <summary>
    ///     Gets or sets the size of the chunk.*
    /// </summary>
    /// <value>
    ///     The size of the chunk.
    /// </value>
    public static int ChunkSize { get; set; } = 100;

    /// <summary>
    ///     Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveDataTableInChunksWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        dapperContext
            .SaveDataTableInChunksWithConnectionAsync(connectionStringName, dataTable, batchSize, progressNotifier)
            .Wait();
    }

    /// <summary>
    ///     Saves the table in chunks asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task SaveDataTableInChunksWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        await dapperContext.SaveTableInChunksWithConnectionAsync(dbConnection, dataTable, batchSize, progressNotifier);

        if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbConnection.CloseConnection();
        }
    }
}