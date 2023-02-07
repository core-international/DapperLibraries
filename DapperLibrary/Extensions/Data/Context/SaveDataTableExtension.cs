using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     SaveExtension class
/// </summary>
public static partial class SaveDataTableExtension
{
    /// <summary>
    ///     Saves the data table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int SaveDataTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return DapperTask.Run(context, async () => await context.SaveDataTableWithConnectionAsync(table,
            connectionStringName, rowPreProcessor, primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix)).Result;
    }

    /// <summary>
    ///     Saves the data table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="logSavedRows">if set to <c>true</c> [log saved rows].</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <param name="useTransaction">if set to <c>true</c> [use transaction].</param>
    /// <returns></returns>
    public static int SaveDataTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false)
    {
        return context.Run(() => context.SaveDataTableWithConnectionAsync(connectionStringName, dataTable, logger,
            progressNotifier,
            logSavedRows, conflictOption, rowUpdatedHandler, useTransaction)).Result;
    }

    /// <summary>
    ///     Saves the data table asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static async Task<int> SaveDataTableWithConnectionAsync(this DapperContext dapperContext, DataTable table,
        string connectionStringName,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        logger?.LogInformation($"Saving worksheet: '{table.TableName}' ");
        var saved = await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName,
            table, ConflictOption.OverwriteChanges, primaryKeySize,
            emptyTable, logger, progressNotifier, rowPreProcessor, addDateSuffix);
        if (saved >= 0)
        {
            n += saved;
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
    /// <param name="useTransaction"></param>
    /// <returns></returns>
    public static async Task<int> SaveDataTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false)
    {
        var columns = await dapperContext.GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable);
        dataTable.PatchBoolColumns(columns);
        var dbDataAdapter = dapperContext.DataAdapterInitializer.InitializeDataAdapterWithConnection(dapperContext,
            connectionStringName, dataTable, conflictOption,
            rowUpdatedHandler);

        var dataSet = new DataSet();
        if (dataTable.DataSet != null)
        {
            dataTable.DataSet.Tables.Remove(dataTable);
        }

        dataSet.Tables.Add(dataTable);
        var connection = dbDataAdapter.SelectCommand?.Connection;
        DbTransaction? beginTransaction = null;
        if (useTransaction)
        {
            if (connection != null)
            {
                beginTransaction = connection.AddTransactionsToDataAdapter(dbDataAdapter);
            }
        }

        var n = 0;
        SavingContainer? savingContainer = null;
        try
        {
            logger?.LogInformation($"Saving table {dataTable.TableName}");
            if (logSavedRows)
            {
                if (logger != null)
                {
                    dapperContext.DatabaseModel.DumpRowsInState(dataTable, logger, DataRowState.Added);
                    dapperContext.DatabaseModel.DumpRowsInState(dataTable, logger, DataRowState.Modified);
                }
            }

            dataTable.PutNullOnEmptyValue();
            var changes = dataTable.GetChanges();
            var hasChanges = changes != null;
            if (hasChanges)
            {
                savingContainer = new SavingContainer(changes!.Rows.Count, progressNotifier);
                dapperContext.Factory.RowUpdating += savingContainer.Factory_RowUpdating;
                dapperContext.Factory.RowUpdated += savingContainer.Factory_RowUpdated!;
            }

            var cancelEventArgs = new CancelEventArgs();
            dapperContext.OnBeforeSaveTable(cancelEventArgs);
            if (!cancelEventArgs.Cancel)
            {
                n = dbDataAdapter.Update(dataSet, dataTable.TableName);
            }

            logger?.LogInformation($"Saved {n} rows for table {dataTable.TableName}");

            if (beginTransaction != null)
            {
                await beginTransaction.CommitAsync();
            }

            dapperContext.Factory.RemoveAllEvents();
            return n;
        }
        catch (Exception e)
        {
            var message = $"Error saving data: {e.Message}";
            if (savingContainer is { Row: { } })
            {
                message += $"\r{dapperContext.DatabaseModel.DumpRow(savingContainer.Row)}";
            }

            logger?.LogError(e, message);
            if (beginTransaction != null)
            {
                await beginTransaction.RollbackAsync();
            }
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return -1;
        }
        finally
        {
            if (savingContainer != null)
            {
                dapperContext.Factory.RowUpdated -= savingContainer.Factory_RowUpdated!;
                dapperContext.Factory.RowUpdating -= savingContainer.Factory_RowUpdating;
            }

            if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
            {
                connection?.CloseConnection();
            }
        }
    }
}