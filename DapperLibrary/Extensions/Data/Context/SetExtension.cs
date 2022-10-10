using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using System.Threading.Tasks;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     SetExtension class.
/// </summary>
public static partial class SetExtension
{
    /// <summary>
    ///     Gets or sets the size of the chunk.*
    /// </summary>
    /// <value>
    ///     The size of the chunk.
    /// </value>
    public static int ChunkSize { get; set; } = 100;

    /// <summary>
    ///     Creates the data table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static async Task CreateDataTableIfNotExistsWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        if (!dbConnection.TableExists(dataTable.TableName))
        {
            await dbConnection.CreateCommand().CreateDataTableAsync(dataTable, primaryKeySize, logger);
        }

        dbConnection.Close();
    }

    /// <summary>
    /// Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task CreateOrEmptyDatabaseTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        await dapperContext.CreateOrEmptyDatabaseTableWithConnectionAsync(connectionStringName, dataTable, tableArchiver,
            archiveSetting,
            primaryKeySize, emptyTable, string.Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            Array.Empty<object>(),
#endif
            logger, progressNotifier);
    }

    /// <summary>
    /// Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyDatabaseTableWithConnection(connectionStringName, dataTable, tableArchiver, archiveSetting,
            primaryKeySize, emptyTable, string.Empty,
#if NETFRAMEWORK
            new object[0],
#else
            Array.Empty<object>(),
#endif
            logger, progressNotifier);
    }

    /// <summary>
    /// Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> empty table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task CreateOrEmptyDatabaseTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        using var dbConnection = dapperContext.CreateConnection(connectionStringName);
#if NET35
        dbConnection.Open();
#else
        await dbConnection.OpenAsync();
#endif
        var dbCommand = dbConnection.CreateCommand();
        if (!dbConnection.TableExists(dataTable.TableName))
        {
            await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, logger);
        }
        else if (emptyTable)
        {
            if (tableArchiver != null)
            {
                await tableArchiver.ArchiveOldTableAsync(dapperContext, connectionStringName, dataTable.TableName,
                    archiveSetting, primaryKeySize, logger, progressNotifier);
            }

            await dbCommand.EmptyDataTableAsync(dataTable.TableName, where, values);
        }
    }

    /// <summary>
    /// Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        dapperContext.CreateOrEmptyDatabaseTableWithConnectionAsync(connectionStringName, dataTable, tableArchiver, archiveSetting,
            primaryKeySize, emptyTable, where, values, logger, progressNotifier).Wait();
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> add date suffix.</param>
    /// <returns></returns>
    public static async Task<int> CreateOrEmptyOriginalAndSaveDataTableWithConnectionAsync(this DapperContext dapperContext, DataTable table,
        string connectionStringName, ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return await dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnectionAsync(table, connectionStringName, conflictOption,
            archiveSetting, primaryKeySize, emptyTable, string.Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            Array.Empty<object>(),
#endif
            logger, progressNotifier,
            tableArchiver, rowPreProcessor, addDateSuffix);
    }

    /// <summary>
    /// Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static async Task<int> CreateOrEmptyOriginalAndSaveDataTableWithConnectionAsync(this DapperContext dapperContext,
        DataTable table,
        string connectionStringName, ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        if (addDateSuffix)
        {
            table.TableName += DateTime.Now.ToString("yyyyMMdd_hhmmss");
        }

        var dataTable = table.CloneWithName();
        var list = table.PrimaryKey.Select(p => p.ColumnName).ToList();
        dataTable.PrimaryKey = dataTable.Columns.Cast<DataColumn>().Where(c => list.Contains(c.ColumnName)).ToArray();
        dataTable.LoadTableAsInsert(table.ToDataReader());

        await dapperContext.CreateOrEmptyDatabaseTableWithConnectionAsync(connectionStringName, dataTable, tableArchiver, archiveSetting,
            primaryKeySize, emptyTable, where, values, logger, progressNotifier);
        if (rowPreProcessor != null)
        {
            if (logger != null)
            {
                logger.LogInformation($"Generating new UUIDs for table {dataTable.TableName}.");
            }

            await rowPreProcessor.PreProcessBeforeSaveAsync(dataTable, dapperContext, connectionStringName, logger,
                progressNotifier);
        }

        var saveDataTable = await dapperContext.SaveChangesInDataTableAsync(connectionStringName, conflictOption, logger,
            progressNotifier, dataTable);

        return saveDataTable;
    }

    public static int CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext dapperContext,
        DataTable table,
        string connectionStringName, ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnectionAsync(table, connectionStringName, conflictOption,
            archiveSetting,
            primaryKeySize, emptyTable, where, values, logger, progressNotifier, tableArchiver, rowPreProcessor,
            addDateSuffix).Result;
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
    public static async Task<DbCommand> CreateTableIfNotExistsWithConnectionAsync(this DapperContext dapperContext, string tableName,
        DataTable dataTable, string connectionStringName, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, primaryKeySize, logger);
        return command;
    }

    /// <summary>
    ///     Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableRow">The loaded entity table row.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task DeleteRowByPrimaryKeyWithConnectionAsync(this DapperContext dapperContext, DataRow tableRow,
        string connectionStringName, IProgressNotifier progressNotifier)
    {
        var clonedTable = tableRow.Table.Clone();

        var dataRow = clonedTable.NewRow();
        dataRow.ItemArray = tableRow.ItemArray;
        clonedTable.Rows.Add(dataRow);
        await dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, clonedTable, progressNotifier);
        tableRow.AcceptChanges();
    }

    /// <summary>
    /// Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableRow">The table row.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowByPrimaryKeyWithConnection(this DapperContext dapperContext, DataRow tableRow,
        string connectionStringName, IProgressNotifier progressNotifier)
    {
        dapperContext.DeleteRowByPrimaryKeyWithConnectionAsync(tableRow, connectionStringName, progressNotifier).Wait();
    }

    /// <summary>
    ///     Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task<int> DeleteRowsByPrimaryKeysWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        var n = 0;
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
#if NET35
        dbConnection.Open();
#else
        await dbConnection.OpenAsync();
#endif
        var dbCommand = dbConnection.CreateCommand();
        var where = string.Empty;
        var i = 0;
        var values = new List<object>();
        var dataRowCollection = dataTable.Rows.Cast<DataRow>().ToArray();
        for (var index = 0; index < dataRowCollection.Length; index++)
        {
            progressNotifier?.SetProgress(index + 1, dataRowCollection.Length);
            var loadedEntityTableRow = dataRowCollection[index];
            var join = string.Join(" AND ", dataTable.PrimaryKey.Select(pk =>
            {
                var argColumnName = pk.ColumnName;
                var value = loadedEntityTableRow[pk];
                values.Add(value);

                var s = $"{argColumnName.EncloseInIdentifiers()}={{{i}}}";
                i++;
                return s;
            }).ToArray());
            where += string.IsNullOrEmpty(where) ? join : $" OR\n {join}";
            if ((index % ChunkSize != 0 || index == 0) && index != dataTable.Rows.Count - 1)
            {
                continue;
            }

            dbCommand.Parameters.Clear();
            if (string.IsNullOrEmpty(where))
            {
                where = "0=1";
            }

            dbCommand.CommandText = $"DELETE FROM {dataTable.TableName} WHERE\n {where}";
            dbCommand.PrepareCommandParameters(dbCommand.CommandText, values.ToArray());
            n += await dbCommand.ExecuteNonQueryAsync();
            where = "";
            i = 0;
            values.Clear();
            progressNotifier?.SetProgress(index, dataTable.Rows.Count);
        }

        dbConnection.Close();
        return n;
    }



    /// <summary>
    /// Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="dataRow"></param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <returns></returns>
    public static int DeleteRowsByPrimaryKeysWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable,
        DataRow dataRow, IProgressNotifier? progressNotifier = null)
    {
        var clone = dataTable.Clone();
        clone.ImportRow(dataRow);
        return dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, clone, progressNotifier).Result;
    }

    public static int DeleteRowsByPrimaryKeysWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, dataTable, progressNotifier).Result;
    }

    /// <summary>
    ///     Executes the non query.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Int32.</returns>
    public static async Task<int> SetDataWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        using var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
#if !NET35 && !NET40
        await dbConnection.OpenAsync();
#else
        dbConnection.Open();
#endif
        dbCommand.PrepareCommandParameters(commandText, values);

#if !NET35 && !NET40
        return await dbCommand.ExecuteNonQueryAsync();
#else
        int n = 0;
        var task = new Task<int>(() =>
        {
            return dbCommand.ExecuteNonQuery();
        });
        task.Start();
        return await task;
#endif
    }

    /// <summary>
    /// Sets the data.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static int SetDataWithConnection(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        return dapperContext.SetDataWithConnectionAsync(connectionStringName, commandText, values).Result;
    }

    /// <summary>
    /// Saves the changes in data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns></returns>
    private static async Task<int> SaveChangesInDataTableAsync(this DapperContext dapperContext, string connectionStringName,
        ConflictOption conflictOption, ILogger? logger, IProgressNotifier? progressNotifier, DataTable dataTable)
    {
        var changes = dataTable.GetChanges();
        var hasChanges = changes != null;
        SavingContainer? savingContainer = null;
        if (hasChanges)
        {
            savingContainer = new SavingContainer(changes!.Rows.Count, progressNotifier);
            dapperContext.Factory.RowUpdated += savingContainer.Factory_RowUpdated;
        }

        var saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, dataTable,
            logger, progressNotifier, false, conflictOption);
        if (savingContainer != null)
        {
            dapperContext.Factory.RowUpdated -= savingContainer.Factory_RowUpdated;
        }

        return saveDataTable;
    }
}