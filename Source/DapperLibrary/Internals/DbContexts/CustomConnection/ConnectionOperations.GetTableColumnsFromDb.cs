using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public DataColumnCollection? GetTableColumnsFromDb(string connectionStringName, DataTable? dataTable)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            GetTableColumnsFromDbAsync(connectionStringName, dataTable));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public async Task<DataColumnCollection?> GetTableColumnsFromDbAsync(string connectionStringName, DataTable? dataTable)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            // This is a metadata probe, so the command and the connection are both released before
            // returning: neither was disposed previously.
            using var dbCommand = dbConnection.CreateCommand();
            try
            {
                if (dapperContext.CommandTimeout != null)
                {
                    dbCommand.CommandTimeout = dapperContext.CommandTimeout.Value;
                }
                dbCommand.Transaction = dapperContext.Transaction;
                dbCommand.CommandText = dataTable?.ToSelect(dapperContext.DatabaseModel);
                await dbConnection.OpenConnectionAsync(dapperContext.Runner);
                if (dapperContext.DatabaseModel.DumpCommand)
                {
                    dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                }
                if (!dapperContext.PauseExecution)
                {
                    // ReSharper disable once UseAwaitUsing
                    using var dataReader = await dbCommand.ExecuteReaderAsync(dapperContext.Behavior.CommandBehavior
#if NET35 || NET40
                        , dapperContext.Runner
#endif
                    );
                    var table = dataReader.ToDataTable();
                    return table.Columns;
                }

                return null;
            }
            finally
            {
                if (dapperContext.Behavior.CommandBehavior != CommandBehavior.CloseConnection &&
                    !dapperContext.Behavior.KeepOpen)
                {
                    dbConnection.CloseConnection();
                }
            }
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return null;
        }
    }
}
