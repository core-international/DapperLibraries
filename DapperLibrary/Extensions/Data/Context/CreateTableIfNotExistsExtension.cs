using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;
using DapperLibrary.Internals.Extensions;
using System;
using DapperLibrary.Exceptions;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableIfNotExistsExtension
{
    /// <summary>
    ///     Creates the data table if not exists.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static bool CreateTableIfNotExistsWithConnection(this DapperContext context,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        return context.Run(() => CreateTableIfNotExistsWithConnectionAsync(context, connectionStringName, dataTable, primaryKeySize, logger)).Result;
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
    public static async Task<bool> CreateTableIfNotExistsWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            if (!await dbConnection.TableExistsAsync(dataTable.TableName))
            {
                await dbConnection.CreateCommand().CreateDataTableAsync(dataTable, primaryKeySize, dapperContext.DatabaseModel, logger);
            }

            if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
            {
                dbConnection.CloseConnection();
            }

            return true;
        }
        catch (Exception e)
        {
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return false;
        }
    }
}