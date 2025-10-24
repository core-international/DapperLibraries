using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Data.Context;

public static partial class CreateTableIfNotExistsExtension
{
    public static bool CreateDataTableIfNotExists(this IDapperContext context,
        DataTable? dataTable, int primaryKeySize = 100, ILogger? logger = null)
    {
        return context.CreateTableIfNotExistsWithConnection(context.ConnectionStringToRead,
            dataTable, primaryKeySize, logger);
    }

    public static async Task<bool> CreateDataTableIfNotExistsAsync(this IDapperContext context,
        DataTable? dataTable, int primaryKeySize = 100, ILogger? logger = null)
    {
        bool b = false;
        var dbConnection = context.CreateConnection(context.ConnectionStringToRead);
        if (dataTable?.TableName != null && !await dbConnection.TableExistsAsync(dataTable.TableName, context.Runner))
        {
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.Transaction = context.Transaction;
            await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, context.DatabaseModel, context.PauseExecution, context.Runner, logger);
            b = true;
        }

        if (((IDapperContextInternal)context).CommandBehaviorHelper!.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbConnection.CloseConnection();
        }

        return b;
    }
}