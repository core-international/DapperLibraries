using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

public static partial class LoadDataTableExtension
{
    public static DataTable? LoadDataTable(this ICustomConnection customConnection,
        DataTable dataTable, string where = "1=1", params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
            customConnection.LoadDataTableAsync(dataTable, where, values));
        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<DataTable?> LoadDataTableAsync(this ICustomConnection customConnection,
        DataTable dataTable, string where = "1=1", params object?[] values)
    {
        var dbConnection = customConnection.Context.CreateConnection(customConnection.ConnectionStringName);
        await dbConnection.OpenConnectionAsync(customConnection.Context.Runner);
        var dbCommand = dbConnection.CreateCommand();
        if (customConnection.Context.CommandTimeout != null)
        {
            dbCommand.CommandTimeout = customConnection.Context.CommandTimeout.Value;
        }
        dbCommand.Transaction = customConnection.Context.Transaction;
        dbCommand.CommandText = dataTable.ToSelect(customConnection.Context.DatabaseModel, where, values);
        if (customConnection.Context.DatabaseModel.DumpCommand)
        {
            customConnection.Context.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
        }
        using var reader = customConnection.Context.PauseExecution ? null : await dbCommand.ExecuteReaderAsync(
#if NET35 || NET40
            ((DapperContext)customConnection.Context).Runner,
#endif
            CommandBehavior.Default
        );
        if (reader != null)
        {
            var table = reader.ToDataTable();
            table.TableName = dataTable.TableName;
            return table;
        }

        return null;
    }
}