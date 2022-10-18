#if NET35
using LoggerLibrary.Interfaces;
#else
using Microsoft.Extensions.Logging;
#endif
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableIfNotExistsExtension
{
    /// <summary>
    ///     Creates the data table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static void CreateTableIfNotExistsWithConnection(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        if (!dbConnection.TableExists(dataTable.TableName))
        {
            dbConnection.CreateCommand().CreateDataTable(dataTable, primaryKeySize, logger);
        }

        if (dapperContext.CommandBehaviorContainer.CommandBehavior == CommandBehavior.CloseConnection)
        dbConnection.CloseConnection();
    }

    /// <summary>
    ///     Create table if not exists with connection as an asynchronous operation.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>A Task representing the asynchronous operation.</returns>
    public static async Task CreateTableIfNotExistsWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        if (!dbConnection.TableExists(dataTable.TableName))
        {
            await dbConnection.CreateCommand().CreateDataTableAsync(dataTable, primaryKeySize, logger);
        }

        if (dapperContext.CommandBehaviorContainer.CommandBehavior == CommandBehavior.CloseConnection)
        dbConnection.CloseConnection();
    }
}