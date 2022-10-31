#if NET35
using LoggerLibrary.Interfaces;
#else
using Microsoft.Extensions.Logging;
#endif
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Extensions.Access;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableIfNotExistsExtension
{
    /// <summary>
    ///     Creates the data table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static void CreateDataTableIfNotExists(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, logger);
    }

    /// <summary>
    ///     Creates the data table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static async Task CreateDataTableIfNotExistsAsync(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        if (!await dbConnection.TableExistsAsync(dataTable.TableName))
        {
            await dbConnection.CreateCommand().CreateDataTableAsync(dataTable, primaryKeySize, logger);
        }

        if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
        {
            dbConnection.CloseConnection();
        }
    }
}