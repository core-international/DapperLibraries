using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class LoadDataTableExtension
{
    public static async Task<DataTable> LoadDataTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, string where = "1=1", params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect(dapperContext.DatabaseModel, where, values);
        if (dapperContext.DumpCommand)
        {
            dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
        }
        using var reader = dapperContext.PauseExecution ? null : await dbCommand.ExecuteReaderAsync();
        var table = reader.ToDataTable();
        table.TableName = dataTable.TableName;
        return table;
    }
}