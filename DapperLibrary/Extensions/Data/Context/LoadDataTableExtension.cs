using System.Data;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.Statements;

namespace DapperLibrary.Data.Context;

public static partial class LoadDataTableExtension
{
    public static async Task<DataTable?> LoadDataTableWithConnectionAsync(this IDapperContext context,
        string connectionStringName, DataTable dataTable, string where = "1=1", params object?[] values)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.Transaction = context.Transaction;
        dbCommand.CommandText = dataTable.ToSelect(context.DatabaseModel, where, values);
        if (context.DumpCommand)
        {
            context.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
        }
        using var reader = context.PauseExecution ? null : await dbCommand.ExecuteReaderAsync(
#if NET35 || NET40
            context.Runner
#endif
        );
        var table = reader.ToDataTable();
        table.TableName = dataTable.TableName;
        return table;
    }
}