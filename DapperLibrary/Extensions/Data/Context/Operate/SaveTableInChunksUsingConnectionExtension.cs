using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context.Operate;

internal static class SaveTableInChunksUsingConnectionExtension
{
    /// <summary>
    ///     Saves the table in chunks.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connection">The connection.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunksWithConnection(this DapperContext context,
        DbConnection connection, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        context.Run(() => context.SaveTableInChunksWithConnectionAsync(connection, dataTable, batchSize, progressNotifier)).Wait();
    }

    /// <summary>
    ///     Saves the table in chunks asynchronous.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connection">The connection.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task SaveTableInChunksWithConnectionAsync(this DapperContext context,
        DbConnection connection, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var dbDataAdapter = context.Factory.CreateDataAdapter();
        var dbCommandBuilder = context.Factory.CreateCommandBuilder();
        dbCommandBuilder!.DataAdapter = dbDataAdapter;
        dbDataAdapter!.SelectCommand = connection.CreateCommand();
        dbDataAdapter.SelectCommand.CommandText = $"select * from {context.EncloseInIdentifiers(dataTable.TableName)}";
        dbDataAdapter.InsertCommand = dbCommandBuilder.GetInsertCommand();
        dbDataAdapter.UpdateCommand = dbCommandBuilder.GetUpdateCommand();
        dbDataAdapter.DeleteCommand = dbCommandBuilder.GetDeleteCommand();
        var chunks = dataTable.ToChunks(batchSize);
        for (var index = 0; index < chunks.Count; index++)
        {
            var chunk = chunks[index];
            progressNotifier?.SetProgress(index + 1, chunks.Count);
            var task = context.Run(() => dbDataAdapter.Update(chunk));
            await task;
        }
    }
}