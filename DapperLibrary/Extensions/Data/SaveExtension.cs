using System;
using System.Data;
using System.Data.Common;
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
/// SaveExtension class
/// </summary>
public static class SaveExtension
{
    /// <summary>
    /// Saves the data set.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> adds the date suffix.</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataSetWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataSet dataSet,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, ILogger logger, IProgressNotifier progressNotifier, bool emptyTable,
        bool addDateSuffix = false)
    {
        var n = 0;
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var saveDataTable = SaveDataTableWithConnection(dapperContext, connectionStringName, dataSet.Tables[i],
                tableArchiver, rowPreProcessor, archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix);
            n += saveDataTable;
            if (saveDataTable < 0)
            {
                return -1;
            }
        }

        return n;
    }

    /// <summary>
    /// Saves the data table with connection.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="table">The table.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable table,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        try
        {
            logger.LogInformation($"Saving worksheet: '{table.TableName}' ");
            var saved = dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(connectionStringName,
                table, ConflictOption.OverwriteChanges, archiveSetting, primaryKeySize,
                emptyTable, logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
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
    /// Saves the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="logSavedRows">if set to <c>true</c> [log saved rows].</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <param name="useTransaction">if set to <c>true</c> [use transaction].</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataTableWithConnection(this DapperContext dapperContext, string connectionStringName, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction=false)
    {
        var columns = dapperContext.GetTableColumnsFromDbWithConnection(connectionStringName, dataTable);
        dataTable.PatchBoolColumns(columns);
        var dbDataAdapter = dapperContext.InitializeDataAdapterWithConnection(connectionStringName, dataTable, conflictOption,
            rowUpdatedHandler);

        var dataSet = new DataSet();
        if (dataTable.DataSet != null)
        {
            dataTable.DataSet.Tables.Remove(dataTable);
        }

        dataSet.Tables.Add(dataTable);
        var connection = dbDataAdapter.SelectCommand.Connection;
        DbTransaction? beginTransaction=null;
        if (useTransaction)
        {
            beginTransaction = connection.AddTransactionsToDataAdapter(dbDataAdapter);
        }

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

            if (logger != null)
            {
                logger.LogInformation($"Saved {n} rows for table {dataTable.TableName}");
            }

            beginTransaction?.Commit();

            dapperContext.Factory.RemoveAllEvents();
            return n;
        }
        catch (Exception e)
        {
            logger.LogError(0, e, $"Error saving data: {e.Message}");
            beginTransaction?.Rollback();
            return -1;
        }
        finally
        {
            connection.Close();
        }
    }

    /// <summary>
    /// Saves the table in chunks with connection.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunksWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var connection = dapperContext.CreateConnection(connectionStringName);
        connection.Open();
        SaveTableInChunks(dapperContext,
            connection, dataTable, batchSize, progressNotifier);

        connection.Close();
    }

    /// <summary>
    /// Saves the table in chunks.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connection">The connection.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void SaveTableInChunks(this DapperContext dapperContext,
        IDbConnection connection, DataTable dataTable, int batchSize, IProgressNotifier? progressNotifier = null)
    {
        var dbDataAdapter = dapperContext.Factory.CreateDataAdapter();
        var dbCommandBuilder = dapperContext.Factory.CreateCommandBuilder();
        dbCommandBuilder!.DataAdapter = dbDataAdapter;
        dbDataAdapter!.SelectCommand = (DbCommand)connection.CreateCommand();
        dbDataAdapter.SelectCommand.CommandText = $"select * from {dataTable.TableName.EncloseInIdentifiers()}";
        dbDataAdapter.InsertCommand = dbCommandBuilder.GetInsertCommand();
        dbDataAdapter.UpdateCommand = dbCommandBuilder.GetUpdateCommand();
        dbDataAdapter.DeleteCommand = dbCommandBuilder.GetDeleteCommand();
        var chunks = dataTable.ToChunks(batchSize);
        for (var index = 0; index < chunks.Count; index++)
        {
            var chunk = chunks[index];
            progressNotifier?.SetProgress(index + 1, chunks.Count);
            dbDataAdapter.Update(chunk);
        }
    }

}