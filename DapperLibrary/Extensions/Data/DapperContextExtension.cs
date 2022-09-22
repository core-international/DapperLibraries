using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data;

/// <summary>
///     DapperExtension class.
/// </summary>
public static class DapperContextExtension
{
    /// <summary>
    ///     Gets or sets the size of the chunk.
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
    public static void CreateDataTableIfNotExists(this DapperContext dapperContext, string connectionStringName,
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
    ///     Creates the or empty database table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> cleans the table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void CreateOrEmptyDatabaseTable(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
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

            dbCommand.EmptyDataTable(dataTable.TableName);
        }

        dbConnection.Close();
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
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
    public static int CreateOrEmptyOriginalAndSaveDataTable(this DapperContext dapperContext, DataTable table,
        string connectionStringName, ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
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

        dapperContext.CreateOrEmptyDatabaseTable(connectionStringName, dataTable, tableArchiver, archiveSetting,
            primaryKeySize, emptyTable, logger, progressNotifier);
        if (rowPreProcessor != null)
        {
            if (logger != null)
            {
                logger.LogInformation($"Generating new UUIDs for table {dataTable.TableName}.");
            }
            rowPreProcessor.PreProcessBeforeSave(dataTable, dapperContext, connectionStringName, logger,
                progressNotifier);
        }

        var changes = dataTable.GetChanges();
        var hasChanges = changes != null;
        SavingContainer? savingContainer = null;
        if (hasChanges)
        {
            savingContainer = new SavingContainer(changes!.Rows.Count, progressNotifier);
            dapperContext.Factory.RowUpdated += savingContainer.Factory_RowUpdated;
        }

        var saveDataTable = dapperContext.SaveDataTable(connectionStringName, dataTable,
            logger, progressNotifier, false, conflictOption);
        if (savingContainer != null)
        {
            dapperContext.Factory.RowUpdated -= savingContainer.Factory_RowUpdated;
        }

        return saveDataTable;
    }

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="dataTable">The loaded table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>IDbCommand.</returns>
    public static IDbCommand CreateTableIfNotExists(this DapperContext dapperContext, string tableName,
        DataTable dataTable, string connectionStringName, int primaryKeySize, ILogger? logger = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var command = dbConnection.CreateTableIfNotExists(dataTable, tableName, primaryKeySize, logger);
        return command;
    }

    /// <summary>
    ///     Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableRow">The loaded entity table row.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowByPrimaryKey(this DapperContext dapperContext, DataRow tableRow,
        string connectionStringName, IProgressNotifier progressNotifier)
    {
        var clonedTable = tableRow.Table.Clone();

        var dataRow = clonedTable.NewRow();
        dataRow.ItemArray = tableRow.ItemArray;
        clonedTable.Rows.Add(dataRow);
        dapperContext.DeleteRowsByPrimaryKeys(connectionStringName, clonedTable, progressNotifier);
        tableRow.AcceptChanges();
    }

    /// <summary>
    ///     Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowsByPrimaryKeys(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        dbConnection.Open();
        var dbCommand = dbConnection.CreateCommand();
        var where = string.Empty;
        for (var index = 0; index < dataTable.Rows.Count; index++)
        {
            progressNotifier?.SetProgress(index + 1, dataTable.Rows.Count);
            var loadedEntityTableRow = dataTable.Rows[index];
            var join = string.Join(" AND ", dataTable.PrimaryKey.Select(pk =>
            {
                var argColumnName = pk.ColumnName;
                var value = loadedEntityTableRow[pk];
                if (value is DateTime d)
                {
                    value = d.ToString("yyyy-MM-ddTHH:mm:ss");
                }

                return
                    $"{argColumnName.EncloseInIdentifiers()}='{value}'";
            }).ToArray());
            where += string.IsNullOrEmpty(where) ? join : $" OR\n {join}";
            if ((index % ChunkSize == 0 && index != 0) || index == dataTable.Rows.Count - 1)
            {
                dbCommand.CommandText = $"DELETE FROM {dataTable.TableName} WHERE\n {where}";
                dbCommand.ExecuteNonQuery();
                where = "";
                progressNotifier?.SetProgress(index, dataTable.Rows.Count);
            }
        }

        dbConnection.Close();
    }

    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static IDataReader GetDataReader(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        dbConnection.Open();
        dbCommand.PrepareCommandParameters(commandText, values);

        var dataReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection);
        return dataReader;
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable GetDataTable(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        var dataReader = dapperContext.GetDataReader(connectionStringName, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    /// <summary>
    ///     Gets a scalar value using the commandText.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
    public static T? GetScalar<T>(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        dbConnection.Open();
        dbCommand.PrepareCommandParameters(commandText, values);

        var executeScalar = dbCommand.ExecuteScalar();
        dbConnection.Close();
        return (T?)(executeScalar == DBNull.Value ? default(T) : executeScalar);
    }

    /// <summary>
    ///     Gets the table columns from database.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>DataColumnCollection.</returns>
    public static DataColumnCollection GetTableColumnsFromDb(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect();
        dbConnection.Open();
        var dataReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection);
        var table = dataReader.ToDataTable();
        return table.Columns;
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
    public static DbDataAdapter InitializeDataAdapter(this DapperContext dapperContext, string connectionStringName,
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
    ///     Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, string where)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        dbConnection.Open();
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect(where);
        var reader = dbCommand.ExecuteReader();
        var table = reader.ToDataTable();
        table.TableName = dataTable.TableName;
        dbConnection.Close();
        return table;
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string connectionStringName, string tableName)
    {
        return LoadTable(context, connectionStringName, tableName, false, "1=1");
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> [as inserted].</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string connectionStringName, string tableName,
        bool asInserted)
    {
        return LoadTable(context, connectionStringName, tableName, asInserted, "1=1");
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string connectionStringName, string tableName,
        string where)
    {
        return context.LoadTable(connectionStringName, tableName, false, where);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string connectionStringName, string tableName,
        bool asInserted, string where)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        dbConnection.Open();

        var tableColumnsFromDb = SelectCommandUtility.ToSelect(tableName, where);
        var command = dbConnection.CreateCommand();
        command.CommandText = tableColumnsFromDb;
        var reader = command.ExecuteReader();
        var dataTable = new DataTable(tableName);
        if (asInserted)
        {
            dataTable.LoadTableAsInsert(reader);
        }
        else
        {
            dataTable.LoadTable(reader);
        }

        dbConnection.Close();
        return dataTable;
    }

    /// <summary>
    ///     Loads the table as inserted.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableAsInserted(this DapperContext context, string connectionStringName,
        string tableName, string where = "1=1")
    {
        return LoadTable(context, connectionStringName, tableName, true, where);
    }

    /// <summary>
    ///     Loads the table from select.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="select">The select.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableFromSelect(this DapperContext context, string connectionStringName, string select,
        params object[] values)
    {
        var dataReader = context.GetDataReader(connectionStringName, select, values);
        var table = new DataTable();
        table.Load(dataReader);
        dataReader.Close();
        return table;
    }

    /// <summary>
    ///     Saves the data set.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> adds the date suffix.</param>
    /// <returns></returns>
    public static int SaveDataSet(this DapperContext dapperContext, DataSet dataSet, string connectionStringName,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, ILogger logger, IProgressNotifier progressNotifier, bool emptyTable, bool addDateSuffix = false)
    {
        var n = 0;
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var saveDataTable = SaveDataTable(dapperContext, dataSet.Tables[i], connectionStringName, tableArchiver,
                rowPreProcessor, archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix);
            n += saveDataTable;
            if (saveDataTable < 0)
            {
                return -1;
            }
        }

        return n;
    }

    public static int SaveDataTable(this DapperContext dapperContext, DataTable table, string connectionStringName,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        try
        {
            logger.LogInformation($"Saving worksheet: '{table.TableName}' ");
            var saved = dapperContext.CreateOrEmptyOriginalAndSaveDataTable(table, connectionStringName,
                ConflictOption.OverwriteChanges, archiveSetting, primaryKeySize, emptyTable,
                logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
            if (saved >= 0)
            {
                n += saved;
            }
        }
        catch (Exception e)
        {
            if (logger != null)
            {
                logger.LogError(0, e, e.Message);
                return -1;
            }

            throw;
        }

        return n;
    }

    /// <summary>
    ///     Saves the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="logSavedRows">if set to <c>true</c> [log saved rows].</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns></returns>
    public static int SaveDataTable(this DapperContext dapperContext, string connectionStringName, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var columns = dapperContext.GetTableColumnsFromDb(connectionStringName, dataTable);
        dataTable.PatchBoolColumns(columns);
        var dbDataAdapter = InitializeDataAdapter(dapperContext, connectionStringName, dataTable, conflictOption,
            rowUpdatedHandler);

        var dataSet = new DataSet();
        if (dataTable.DataSet != null)
        {
            dataTable.DataSet.Tables.Remove(dataTable);
        }

        dataSet.Tables.Add(dataTable);
        var connection = dbDataAdapter.SelectCommand.Connection;
        var beginTransaction = connection.AddTransactionsToDataAdapter(dbDataAdapter);

        try
        {
            logger?.LogInformation($"Saving table {dataTable.TableName}");
            if (logSavedRows)
            {
                if (logger != null)
                {
                    dataTable.DumpRowsInState(logger, DataRowState.Added);
                    dataTable.DumpRowsInState(logger, DataRowState.Modified);
                }
            }

            dataTable.PutNullOnEmptyValue();
            SavingContainer? savingContainer = null;
            var changes = dataTable.GetChanges();
            var hasChanges = changes != null;
            if (hasChanges)
            {
                savingContainer = new SavingContainer(changes!.Rows.Count, progressNotifier);
                dapperContext.Factory.RowUpdated += savingContainer.Factory_RowUpdated;
            }
            var n = dbDataAdapter.Update(dataSet, dataTable.TableName);
            if (savingContainer != null)
            {
                dapperContext.Factory.RowUpdated -= savingContainer.Factory_RowUpdated;
            }

            logger.LogInformation($"Saved {n} rows for table {dataTable.TableName}");
            beginTransaction.Commit();

            dapperContext.Factory.RemoveAllEvents();
            return n;
        }
        catch (Exception e)
        {
            logger.LogError(0, e, $"Error saving data: {e.Message}");
            beginTransaction.Rollback();
            return -1;
        }
        finally
        {
            connection.Close();
        }
    }

    /// <summary>
    ///     Executes the non query.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Int32.</returns>
    public static int SetData(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        dbConnection.Open();
        dbCommand.PrepareCommandParameters(commandText, values);

        return dbCommand.ExecuteNonQuery();
    }

    private class SavingContainer
    {
        private readonly int _numberOfChanges;
        private readonly IProgressNotifier? _progressNotifier;
        private int _currentProgress;

        public SavingContainer(int numberOfChanges, IProgressNotifier? progressNotifier)
        {
            _numberOfChanges = numberOfChanges;
            _progressNotifier = progressNotifier;
        }

        public void Factory_RowUpdated(object sender, RowUpdatedEventArgs e)
        {
            _currentProgress++;
            _progressNotifier?.SetProgress(_currentProgress, _numberOfChanges);
        }
    }

    private class RowUpdatedContainer
    {
        private readonly EventHandler<RowUpdatedEventArgs> _rowUpdatedHandler;

        public RowUpdatedContainer(EventHandler<RowUpdatedEventArgs> rowUpdatedHandler)
        {
            _rowUpdatedHandler = rowUpdatedHandler;
        }

        public void Factory_RowUpdated(object sender, RowUpdatedEventArgs e)
        {
            _rowUpdatedHandler.Invoke(sender, e);
        }
    }
}