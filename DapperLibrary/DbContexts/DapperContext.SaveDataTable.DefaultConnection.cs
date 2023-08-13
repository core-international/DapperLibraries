using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual int SaveDataTableWithConnection(DataTable? table, string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var runAsync = Runner.ExecuteAsync(async () => await SaveDataTableWithConnectionAsync(table, connectionStringName,
            rowPreProcessor, primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual int SaveDataTableWithConnection(string connectionStringName, DataTable? dataTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false)
    {
        var runAsync = Runner.ExecuteAsync(() => SaveDataTableWithConnectionAsync(connectionStringName, dataTable, logger,
            progressNotifier, logSavedRows, conflictOption, rowUpdatedHandler, useTransaction));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<int> SaveDataTableWithConnectionAsync(DataTable? table, string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        logger?.LogInformation($"Saving worksheet: '{table?.TableName}' ");
        var saved = await this.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName, table,
            ConflictOption.OverwriteChanges, primaryKeySize,
            emptyTable, logger, progressNotifier, rowPreProcessor, addDateSuffix);
        if (saved >= 0)
        {
            n += saved;
        }

        return n;
    }

    public virtual async Task<int> SaveDataTableWithConnectionAsync(string connectionStringName, DataTable? dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false)
    {
        var columns = await this.GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable);
        if (columns != null)
        {
            dataTable.PatchBoolColumns(columns);
        }

        var dbDataAdapter = await DataAdapterInitializer.InitializeDataAdapterWithConnectionAsync(this,
            connectionStringName, dataTable, conflictOption,
            rowUpdatedHandler);

        var dataSet = new DataSet();
        if (dataTable?.DataSet != null)
        {
            dataTable.DataSet.Tables.Remove(dataTable);
        }

        if (dataTable != null)
        {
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
                        DatabaseModel.DumpRowsInState(dataTable, logger, DataRowState.Added);
                        DatabaseModel.DumpRowsInState(dataTable, logger, DataRowState.Modified);
                    }
                }

                dataTable.PutNullOnEmptyValue();
                var changes = dataTable.GetChanges();
                var hasChanges = changes != null;
                if (hasChanges)
                {
                    savingContainer = new SavingContainer(changes!.Rows.Count, progressNotifier);
                    Factory.RowUpdating += savingContainer.Factory_RowUpdating;
                    Factory.RowUpdated += savingContainer.Factory_RowUpdated;
                }

                var cancelEventArgs = new CancelEventArgs();
                ((IDapperContextInternal)this).OnBeforeSaveTable(cancelEventArgs);
                if (!cancelEventArgs.Cancel)
                {
                    n = dbDataAdapter.Update(dataSet, dataTable.TableName);
                }

                logger?.LogInformation($"Saved {n} rows for table {dataTable.TableName}");

                if (beginTransaction != null)
                {
                    await beginTransaction.CommitAsync();
                }

                Factory.RemoveAllEvents();
                return n;
            }
            catch (Exception e)
            {
                var message = $"Error saving data: {e.Message}";
                if (savingContainer is { Row: not null })
                {
                    message += $"\r{DatabaseModel.DumpRow(savingContainer.Row)}";
                }

                logger?.LogError(e, message);
                if (beginTransaction != null)
                {
                    await beginTransaction.RollbackAsync();
                }

                var thisException = new DapperContextException(e);
                if (ThrowExceptions)
                {
                    throw thisException;
                }

                Exception = thisException;

                return -1;
            }
            finally
            {
                if (savingContainer != null)
                {
                    Factory.RowUpdated -= savingContainer.Factory_RowUpdated;
                    Factory.RowUpdating -= savingContainer.Factory_RowUpdating;
                }

                var commandBehaviorHelper = ((IDapperContextInternal)this).CommandBehaviorHelper;
                if (commandBehaviorHelper != null &&
                    commandBehaviorHelper.CommandBehavior != CommandBehavior.CloseConnection)
                {
                    connection?.CloseConnection();
                }
            }
        }

        return 0;
    }
}