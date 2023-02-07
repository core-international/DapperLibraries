using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using System.Linq;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.Exceptions;
using static System.String;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateTableExtension
{
    /// <summary>
    ///     Creates the or empty database table with connection.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable,
            logger, progressNotifier);
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext context,
        string connectionStringName, DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return context.Run(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName, table,
            conflictOption,
            primaryKeySize, emptyTable, logger, progressNotifier, rowPreProcessor,
            addDateSuffix)).Result;
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> add date suffix.</param>
    /// <returns></returns>
    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName, conflictOption,
            primaryKeySize, emptyTable, Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            Array.Empty<object>(),
#endif
            logger, progressNotifier, rowPreProcessor, addDateSuffix);
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
        DataTable table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        if (addDateSuffix)
        {
            table.TableName += DateTime.Now.ToString("yyyyMMdd_hhmmss");
        }

        var dataTable = table.CloneWithName();
        var list = table.PrimaryKey.Select(p => p.ColumnName).ToList();
        dataTable.PrimaryKey = dataTable.Columns.Cast<DataColumn>().Where(c => list.Contains(c.ColumnName)).ToArray();
        dataTable.LoadTableAsInsert(table.ToDataReader());

        await dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable, 
            primaryKeySize, emptyTable, where, values, logger, progressNotifier);
        if (rowPreProcessor != null)
        {
            logger?.LogInformation($"Generating new UUIDs for table {dataTable.TableName}.");

            await rowPreProcessor.PreProcessBeforeSaveAsync(dataTable, dapperContext, connectionStringName, logger,
                progressNotifier);
        }

        var saveDataTable = await SaveChangesInDataTable.SaveChangesInDataTableAsync(dapperContext,
            connectionStringName, conflictOption,
            logger,
            progressNotifier, dataTable);

        return saveDataTable;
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
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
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
            await dbCommand.EmptyDataTableAsync(dapperContext.DatabaseModel, dapperContext.ParameterModel, dataTable.TableName, where, values);
        }
    }
    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="dataTable">The loaded table.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>IDbCommand.</returns>
    public static IDbCommand CreateTableIfNotExists(this DapperContext dapperContext,
        string tableName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        return dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable,
            tableName, primaryKeySize, logger);
    }

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static DbCommand CreateTableIfNotExistsWithConnection(this DapperContext context,
        string connectionStringName,
        DataTable dataTable, string tableName,
        int primaryKeySize, ILogger? logger = null)
    {
        return context.Run(() => context
            .CreateTableIfNotExistsWithConnectionAsync(connectionStringName, tableName, dataTable, primaryKeySize,
                logger)).Result;
    }

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="dataTable">The loaded table.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DbCommand.</returns>
    public static async Task<DbCommand> CreateTableIfNotExistsWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, string tableName, DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize, dapperContext.DatabaseModel, logger);
        return command;
    }

    /// <summary>
    ///     Drops the table if exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static string DropTableIfExists(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnection(connectionStringName, dataTable, logger);
    }

    /// <summary>
    ///     Drops the table if exists asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static Task DropTableIfExistsAsync(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ILogger? logger = null)
    {
        return dapperContext.DropTableIfExistsWithConnectionAsync(connectionStringName, dataTable, logger);
    }

    /// <summary>
    ///     Drops the table if exists with connection.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringToRead">The dapper context connection string to read.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static string DropTableIfExistsWithConnection(this DapperContext context, string connectionStringToRead,
        DataTable dataTable, ILogger? logger = null)
    {
        Task<string> returnValue= Empty.FromResult();
        context.Run(() => returnValue=context.DropTableIfExistsWithConnectionAsync(connectionStringToRead, dataTable, logger)).Wait();
        return returnValue.Result;
    }

    /// <summary>
    ///     Drops the table if exists with connection asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dapperContextConnectionStringToRead">The dapper context connection string to read.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    public static async Task<string> DropTableIfExistsWithConnectionAsync(this DapperContext dapperContext,
        string dapperContextConnectionStringToRead, DataTable dataTable, ILogger? logger = null)
    {
        try
        {
            var connection = dapperContext.CreateConnection(dapperContextConnectionStringToRead);
            if (await connection.TableExistsAsync(dataTable.TableName))
            {
                var commandText = $"drop table {dapperContext.EncloseInIdentifiers(dataTable.TableName)}";
                dapperContext.SetData(commandText);
                CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{dataTable.TableName}");
                CacheUtility.Instance.RemoveValueFromCache("Tables");
                return commandText;
            }
            return Empty;
        }
        catch (Exception e)
        {
            logger?.LogError(
#if NET35
                e,
#else
                0,
#endif
                e.Message);
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return Empty;
        }
    }
}