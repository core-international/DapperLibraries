using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;
using DapperLibrary.Internals.Extensions;
using System;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Exceptions;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableIfNotExistsExtension
{
    public static bool CreateTableIfNotExistsWithConnection(this DapperContext context,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        return context.RunAsync(() => CreateTableIfNotExistsWithConnectionAsync(context, connectionStringName, dataTable, primaryKeySize, logger)).WaitForTask();
    }

    public static async Task<bool> CreateTableIfNotExistsWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            if (!await dbConnection.TableExistsAsync(dataTable.TableName))
            {
                await dbConnection.CreateCommand().CreateDataTableAsync(dataTable, primaryKeySize, dapperContext.DatabaseModel, dapperContext.PauseExecution, logger);
            }

            if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
            {
                dbConnection.CloseConnection();
            }

            return true;
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return false;
        }
    }
}