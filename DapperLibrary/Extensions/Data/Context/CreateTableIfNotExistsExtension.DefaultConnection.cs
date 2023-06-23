using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableIfNotExistsExtension
{
    public static void CreateDataTableIfNotExists(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize = 100, ILogger? logger = null)
    {
        dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, logger);
    }

    public static async Task CreateDataTableIfNotExistsAsync(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize = 100, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        if (!await dbConnection.TableExistsAsync(dataTable.TableName))
        {
            await dbConnection.CreateCommand().CreateDataTableAsync(dataTable, primaryKeySize, dapperContext.DatabaseModel, dapperContext.PauseExecution, logger);
        }

        if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbConnection.CloseConnection();
        }
    }
}