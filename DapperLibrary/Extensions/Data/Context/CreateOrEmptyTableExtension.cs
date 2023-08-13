using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using DapperLibrary.Statements;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace DapperLibrary.Data.Context;

public static partial class CreateOrEmptyTableExtension
{
    public static bool CreateOrEmptyTableWithConnection(this IDapperContext context, string connectionStringName,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return context.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
            default(object).EmptyArray(),
            logger, progressNotifier);
    }

    public static bool CreateOrEmptyTableWithConnection(this IDapperContext context, string connectionStringName,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, string where, object?[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, where, values, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<bool> CreateOrEmptyTableWithConnectionAsync(this IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return await context.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
            default(object).EmptyArray(), logger);
    }

    public static async Task<bool> CreateOrEmptyTableWithConnectionAsync(this IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, string where, object?[] values, ILogger? logger = null)
    {
        try
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.Transaction = context.Transaction;
            if (!await dbConnection.TableExistsAsync(dataTable?.TableName ?? string.Empty, context.Runner))
            {
                await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, context.DatabaseModel, context.PauseExecution, context.Runner, logger);
            }
            else if (emptyTable)
            {
                await dbCommand.EmptyDataTableAsync(context.DatabaseModel, context.ParameterModel,
                    dataTable.TableName, where, context.PauseExecution, context.Runner, values);
            }

            return true;
        }
        catch (Exception e)
        {
            logger?.LogError(e, e.Message);

            var dapperContextException = new DapperContextException(e);
            if (context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            context.Exception = dapperContextException;

            return false;
        }
    }
}