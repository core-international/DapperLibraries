using System;
using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateOrEmptyTableExtension
{
    public static bool CreateOrEmptyTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return context.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
            default(object).EmptyArray(),
            logger, progressNotifier);
    }

    public static bool CreateOrEmptyTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return context.RunAsync(() => context.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, where, values, logger)).WaitForTask();
    }

    public static async Task<bool> CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return await dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
            default(object).EmptyArray(), logger);
    }

    public static async Task<bool> CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection);
            var dbCommand = dbConnection.CreateCommand();
            int? v;
            if (!await dbConnection.TableExistsAsync(dataTable.TableName))
            {
                v = await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, dapperContext.DatabaseModel, dapperContext.PauseExecution, logger);
            }
            else if (emptyTable)
            {
                v= await dbCommand.EmptyDataTableAsync(dapperContext.DatabaseModel, dapperContext.ParameterModel,
                    dataTable.TableName, where, dapperContext.PauseExecution, values);
            }

            return true;
        }
        catch (Exception e)
        {
            logger?.LogError(e, e.Message);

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