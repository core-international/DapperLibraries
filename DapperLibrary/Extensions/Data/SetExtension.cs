using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data;

/// <summary>
///     SetExtension class.
/// </summary>
public static class SetExtension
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
    public static void CreateDataTableIfNotExistsWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, int primaryKeySize, ILogger? logger)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        if (!dbConnection.TableExists(dataTable.TableName))
        {
            dbConnection.CreateCommand().CreateDataTable(dataTable, primaryKeySize, logger);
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
    public static void CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        CreateOrEmptyDatabaseTableWithConnection(dapperContext, connectionStringName, dataTable, tableArchiver, archiveSetting,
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
    public static void CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        dbConnection.Open();
        var dbCommand = dbConnection.CreateCommand();
        if (!dbConnection.TableExists(dataTable.TableName))
        {
            dbCommand.CreateDataTable(dataTable, primaryKeySize, logger);
        }
        else if (emptyTable)
        {
            if (tableArchiver != null)
            {
                tableArchiver.ArchiveOldTable(dapperContext, connectionStringName, dataTable.TableName,
                    archiveSetting, primaryKeySize, logger, progressNotifier);
            }

            dbCommand.EmptyDataTable(dataTable.TableName, where, values);
        }

        dbConnection.Close();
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
    public static int CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable table,
        ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return CreateOrEmptyOriginalAndSaveDataTableWithConnection(dapperContext, connectionStringName, table,
            conflictOption, archiveSetting, primaryKeySize, emptyTable, string.Empty,
#if NETFRAMEWORK
            new object[0],

#else
            Array.Empty<object>(),
#endif
            logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
    }

    /// <summary>
    /// Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="table">The table.</param>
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
    public static int CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable table,
        ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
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

        dapperContext.CreateOrEmptyDatabaseTableWithConnection(connectionStringName, dataTable, tableArchiver, archiveSetting,
            primaryKeySize, emptyTable, where, values, logger, progressNotifier);
        if (rowPreProcessor != null)
        {
            if (logger != null)
            {
                logger.LogInformation($"Generating new UUIDs for table {dataTable.TableName}.");
            }
            rowPreProcessor.PreProcessBeforeSave(dataTable, dapperContext, connectionStringName, logger,
                progressNotifier);
        }

        var saveDataTable = SaveChangesInDataTableWithConnection(dapperContext, connectionStringName, conflictOption, logger, progressNotifier, dataTable);

        return saveDataTable;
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
    /// <returns>IDbCommand.</returns>
    public static IDbCommand CreateTableIfNotExistsWithConnection(this DapperContext dapperContext, string connectionStringName,
        string tableName,
        DataTable dataTable, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var command = dbConnection.CreateTableIfNotExists(dataTable, tableName, primaryKeySize, logger);
        return command;
    }

    /// <summary>
    ///     Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableRow">The loaded entity table row.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowByPrimaryKeyWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataRow tableRow,
        IProgressNotifier progressNotifier)
    {
        var clonedTable = tableRow.Table.Clone();

        var dataRow = clonedTable.NewRow();
        dataRow.ItemArray = tableRow.ItemArray;
        clonedTable.Rows.Add(dataRow);
        dapperContext.DeleteRowsByPrimaryKeysWithConnection(connectionStringName, clonedTable, progressNotifier);
        tableRow.AcceptChanges();
    }

    /// <summary>
    ///     Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static int DeleteRowsByPrimaryKeysWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        int n = 0;
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        dbConnection.Open();
        var dbCommand = dbConnection.CreateCommand();
        var where = string.Empty;
        int i = 0;
        var values = new List<object>();
        for (var index = 0; index < dataTable.Rows.Count; index++)
        {
            progressNotifier?.SetProgress(index + 1, dataTable.Rows.Count);
            var loadedEntityTableRow = dataTable.Rows[index];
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
            if ((index % ChunkSize == 0 && index != 0) || index == dataTable.Rows.Count - 1)
            {
                dbCommand.Parameters.Clear();
                if (string.IsNullOrEmpty(where))
                {
                    where = "0=1";
                }
                dbCommand.CommandText = $"DELETE FROM {dataTable.TableName} WHERE\n {where}";
                dbCommand.PrepareCommandParameters(dbCommand.CommandText, values.ToArray());
                n += dbCommand.ExecuteNonQuery();
                where = "";
                i = 0;
                values.Clear();
                progressNotifier?.SetProgress(index, dataTable.Rows.Count);
            }
        }

        dbConnection.Close();
        return n;
    }

    /// <summary>
    ///     Initializes the data adapter.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="overwriteChanges">The overwrite changes.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns></returns>
    public static DbDataAdapter InitializeDataAdapterWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        dbConnection.Open();
        var dbCommand = dbConnection.CreateCommand();
        var dbDataAdapter = dapperContext.Factory.CreateDataAdapter();
        if (rowUpdatedHandler != null)
        {
            dapperContext.Factory.RowUpdated += new RowUpdatedContainer(rowUpdatedHandler).Factory_RowUpdated;
        }

        dbDataAdapter!.SelectCommand = (DbCommand)dbCommand;
        dbCommand.CommandText = dataTable.ToSelect();
        var dbCommandBuilder = dapperContext.Factory.CreateCommandBuilder();
        dbCommandBuilder!.ConflictOption = overwriteChanges;
        dbCommandBuilder.DataAdapter = dbDataAdapter;
        var builder = dbCommandBuilder;
        dbDataAdapter.InsertCommand = builder.GetInsertCommand();
        if (dataTable.PrimaryKey.Length > 0)
        {
            dbDataAdapter.UpdateCommand = builder.GetUpdateCommand();
            dbDataAdapter.DeleteCommand = builder.GetDeleteCommand();
        }

        return dbDataAdapter;
    }

    /// <summary>
    ///     Executes the non query.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Int32.</returns>
    public static int SetDataWithConnection(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        dbConnection.Open();
        dbCommand.PrepareCommandParameters(commandText, values);

        return dbCommand.ExecuteNonQuery();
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
    public static int SaveChangesInDataTableWithConnection(this DapperContext dapperContext, string connectionStringName,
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

        var saveDataTable = dapperContext.SaveDataTableWithConnection(connectionStringName, dataTable,
            logger, progressNotifier, false, conflictOption);
        if (savingContainer != null)
        {
            dapperContext.Factory.RowUpdated -= savingContainer.Factory_RowUpdated;
        }

        return saveDataTable;
    }

}