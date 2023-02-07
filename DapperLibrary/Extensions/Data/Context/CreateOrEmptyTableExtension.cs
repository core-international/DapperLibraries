using System;
using System.Data;
using System.Threading.Tasks;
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
    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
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

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static bool CreateOrEmptyTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return context.Run(() => context.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, where, values, logger)).Result;
    }

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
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

    /// <summary>
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> empty table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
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
            if (!await dbConnection.TableExistsAsync(dataTable.TableName))
            {
                await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, dapperContext.DatabaseModel, logger);
            }
            else if (emptyTable)
            {
                await dbCommand.EmptyDataTableAsync(dapperContext.DatabaseModel, dapperContext.ParameterModel,
                    dataTable.TableName, where, values);
            }

            return true;
        }
        catch (Exception e)
        {
            logger?.LogError(e, e.Message);

            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return false;
        }
    }
}