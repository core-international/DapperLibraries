using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

public static partial class LoadDataTableFromNameExtension
{
    extension(ICustomConnection customConnection)
    {
        public (DataTable? Table, string SqlStatement) LoadDataTableFromName(
            string tableName, bool asInserted = false, string where = "1=1", 
            params object?[] values)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() => 
                LoadDataTableFromNameAsync(customConnection, tableName, 
                    asInserted, where));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public (DataTable? Table, string SqlStatement) LoadDataTableFromName(
             string tableName, string where = "1=1", params object?[] values)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() => 
                LoadDataTableFromNameAsync(customConnection, tableName, 
                    false, where));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<(DataTable? Table, string SqlStatement)> LoadDataTableFromNameAsync(
             string tableName, bool asInserted = false, string where = "1=1", 
            params object?[] values)
        {
            var dbConnection = ((DapperContext)customConnection.Context).CreateConnection(customConnection.ConnectionStringName);
            await dbConnection.OpenConnectionAsync(((DapperContext)customConnection.Context).Runner);

            var tableColumnsFromDb = SelectCommandUtility.ToSelect(customConnection.Context.DatabaseModel,tableName, where, values);
            var executeReaderAsync = await dbConnection.ExecuteReaderAsync(
                tableColumnsFromDb, customConnection.Context.PauseExecution,customConnection.Context.CommandTimeout, ((DapperContext)customConnection.Context).Runner, 
                ((DapperContext)customConnection.Context).Transaction, CommandBehavior.Default);
            if (customConnection.Context.DatabaseModel.DumpCommand)
            {
                customConnection.Context.DatabaseModel.AppendDumpedCommand(executeReaderAsync.SqlStatement);
            }
            using var reader = executeReaderAsync.Reader;
            var dataTable = new DataTable(tableName);
            if (!customConnection.Context.PauseExecution)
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

        public Task<(DataTable? Table, string SqlStatement)> LoadDataTableFromNameAsync(
             string tableName, string where = "1=1", params object?[] values)
        {
            return LoadDataTableFromNameAsync(customConnection, tableName, false, where, values);
        }
    }
}