using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class LoadDataTableFromNameExtension
{
    public static (DataTable, string) LoadDataTableFromNameWithConnection(this DapperContext context, string connectionStringName,
        string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return context.RunAsync(() => LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName, asInserted, where)).WaitForTask();
    }

    public static (DataTable, string) LoadDataTableFromNameWithConnection(this DapperContext context, string connectionStringName,
        string tableName,
        string where = "1=1", params object[] values)
    {
        return context.RunAsync(() => LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName, false, where)).WaitForTask();
    }

    public static async Task<(DataTable, string)> LoadDataTableFromNameWithConnectionAsync(this DapperContext context,
        string connectionStringName, string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);

        var tableColumnsFromDb = SelectCommandUtility.ToSelect(context.DatabaseModel, tableName, where, values);
        var executeReaderAsync = await dbConnection.ExecuteReaderAsync(tableColumnsFromDb, context.PauseExecution);
        if (context.DumpCommand)
        {
            context.DatabaseModel.AppendDumpedCommand(executeReaderAsync.Item2);
        }
        using var reader = executeReaderAsync.Item1;
        var dataTable = new DataTable(tableName);
        if (!context.PauseExecution)
        {
            if (asInserted)
            {
                if (reader == null)
                {
                    return (dataTable, executeReaderAsync.Item2);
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

        return (dataTable, executeReaderAsync.Item2);
    }

    public static Task<(DataTable, string)> LoadDataTableFromNameWithConnectionAsync(this DapperContext context,
        string connectionStringName, string tableName,
        string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName,
            false, where, values);
    }
}