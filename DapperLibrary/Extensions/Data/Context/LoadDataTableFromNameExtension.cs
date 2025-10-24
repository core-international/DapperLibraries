using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.Statements;

namespace DapperLibrary.Data.Context;

public static partial class LoadDataTableFromNameExtension
{
    public static (DataTable? Table, string SqlStatement) LoadDataTableFromNameWithConnection(this IDapperContext context, string connectionStringName,
        string tableName, bool asInserted = false, string where = "1=1", params object?[] values)
    {
        var runAsync = context.Runner.ExecuteAsync(() => LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName, asInserted, where));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static (DataTable? Table, string SqlStatement) LoadDataTableFromNameWithConnection(this IDapperContext context, string connectionStringName,
        string tableName, string where = "1=1", params object?[] values)
    {
        var runAsync = context.Runner.ExecuteAsync(() => LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName, false, where));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<(DataTable? Table, string SqlStatement)> LoadDataTableFromNameWithConnectionAsync(this IDapperContext context,
        string connectionStringName, string tableName, bool asInserted = false, string where = "1=1", params object?[] values)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner);

        var tableColumnsFromDb = SelectCommandUtility.ToSelect(context.DatabaseModel, tableName, where, values);
        var executeReaderAsync = await dbConnection.ExecuteReaderAsync(tableColumnsFromDb, context.PauseExecution, context.Runner, context.Transaction);
        if (context.DumpCommand)
        {
            context.DatabaseModel.AppendDumpedCommand(executeReaderAsync.SqlStatement);
        }
        using var reader = executeReaderAsync.Reader;
        var dataTable = new DataTable(tableName);
        if (!context.PauseExecution)
        {
            if (asInserted)
            {
                if (reader == null)
                {
                    return (dataTable, executeReaderAsync.SqlStatement);
                }

                dataTable.LoadTableAsInsert(reader);
            }
            else
            {
                if (reader != null)
                {
                    dataTable.Load(reader);
                }
            }
        }

        return (dataTable, executeReaderAsync.SqlStatement);
    }

    public static Task<(DataTable? Table, string SqlStatement)> LoadDataTableFromNameWithConnectionAsync(this IDapperContext context,
        string connectionStringName, string tableName, string where = "1=1", params object?[] values)
    {
        return LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName,
            false, where, values);
    }
}