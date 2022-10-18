using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context.Operate;

internal static class SaveTableInChunksUsingConnectionExtension
{
    /// <summary>
    ///     Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connection">The connection.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunksWithConnection(this DapperContext dapperContext,
        DbConnection connection, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.SaveTableInChunksWithConnectionAsync(connection, dataTable, batchSize, progressNotifier).Wait();
    }

    /// <summary>
    ///     Saves the table in chunks asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connection">The connection.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task SaveTableInChunksWithConnectionAsync(this DapperContext dapperContext,
        DbConnection connection, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var dbDataAdapter = dapperContext.Factory.CreateDataAdapter();
        var dbCommandBuilder = dapperContext.Factory.CreateCommandBuilder();
        dbCommandBuilder!.DataAdapter = dbDataAdapter;
        dbDataAdapter!.SelectCommand = connection.CreateCommand();
        dbDataAdapter.SelectCommand.CommandText = $"select * from {dataTable.TableName.EncloseInIdentifiers()}";
        dbDataAdapter.InsertCommand = dbCommandBuilder.GetInsertCommand();
        dbDataAdapter.UpdateCommand = dbCommandBuilder.GetUpdateCommand();
        dbDataAdapter.DeleteCommand = dbCommandBuilder.GetDeleteCommand();
        var chunks = dataTable.ToChunks(batchSize);
        for (var index = 0; index < chunks.Count; index++)
        {
            var chunk = chunks[index];
            progressNotifier?.SetProgress(index + 1, chunks.Count);
            var task = new Task(() => dbDataAdapter.Update(chunk));
#pragma warning disable CS0618
            task.Start();
#pragma warning restore CS0618
            await task;
        }
    }
}