using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Model;
using System.Threading.Tasks;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Context.Operate;
#if NETSTANDARD || NET45 || NET40
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
/// SaveExtension class
/// </summary>
public static partial class SaveExtension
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
    /// <returns></returns>
    public static async Task<int> SaveDataSetWithConnectionAsync(this DapperContext dapperContext, DataSet dataSet, string connectionStringName,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, ILogger logger, IProgressNotifier progressNotifier, bool emptyTable,
        bool addDateSuffix = false)
    {
        var n = 0;
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(dataSet.Tables[i], connectionStringName, tableArchiver,
                rowPreProcessor, archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix);
            n += saveDataTable;
            if (saveDataTable < 0)
            {
                return -1;
            }
        }

        return n;
    }

    /// <summary>
    /// Saves the data set.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int SaveDataSetWithConnection(this DapperContext dapperContext, DataSet dataSet,
        string connectionStringName,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, ILogger logger, IProgressNotifier progressNotifier, bool emptyTable,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnectionAsync(dataSet, connectionStringName, tableArchiver, rowPreProcessor, archiveSetting,
            primaryKeySize, logger, progressNotifier, emptyTable, addDateSuffix).Result;
    }

    /// <summary>
    /// Saves the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="logSavedRows">if set to <c>true</c> [log saved rows].</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns>System.Int32.</returns>
    public static int SaveDataTable(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.SaveDataTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger, progressNotifier, logSavedRows, conflictOption,
            rowUpdatedHandler, false);
    }

    /// <summary>
    /// Saves the data table asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static async Task<int> SaveDataTableWithConnectionAsync(this DapperContext dapperContext, DataTable table, string connectionStringName,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        try
        {
            logger.LogInformation($"Saving worksheet: '{table.TableName}' ");
            var saved = await dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnectionAsync(table, connectionStringName,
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
    /// Saves the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int SaveDataTableWithConnection(this DapperContext dapperContext, DataTable table,
        string connectionStringName,
        ITableArchiver? tableArchiver, IRowPreProcessor? rowPreProcessor, ArchiveSetting archiveSetting,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(table, connectionStringName, tableArchiver, rowPreProcessor, archiveSetting,
            primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix).Result;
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
    /// <param name="useTransaction"></param>
    /// <returns></returns>
    public static async Task<int> SaveDataTableWithConnectionAsync(this DapperContext dapperContext, string connectionStringName, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false)
    {
        var columns = await dapperContext.GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable);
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
        DbTransaction? beginTransaction = null;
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
    /// <returns></returns>
    public static int SaveDataTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, dataTable, logger, progressNotifier, logSavedRows,
            conflictOption, rowUpdatedHandler, useTransaction).Result;
    }
}