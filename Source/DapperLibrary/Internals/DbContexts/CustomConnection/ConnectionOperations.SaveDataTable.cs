using DapperLibrary.Data;
using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.DbContexts.Model;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public virtual int SaveDataTable(string connectionStringName,
        DataTable? table,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        bool addDateSuffix = false)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(async () =>
            await SaveDataTableAsync(connectionStringName,
                table, rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual int SaveDataTable(string connectionStringName, DataTable? dataTable,
        bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            SaveDataTableAsync(connectionStringName, dataTable,
                logSavedRows, conflictOption, rowUpdatedHandler));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<int> SaveDataTableAsync(string connectionStringName, DataTable? table,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        bool addDateSuffix = false)
    {
        var n = 0;
        dapperContext.DatabaseModel.Logger?.LogInformation($"Saving worksheet: '{table?.TableName}' ");
        var saved = await dapperContext.WithConnection.CreateOrEmptyOriginalAndSaveTableAsync(
            table, connectionStringName, ConflictOption.OverwriteChanges, primaryKeySize,
            emptyTable, string.Empty, [], rowPreProcessor, addDateSuffix);
        if (saved >= 0)
        {
            n += saved;
        }

        return n;
    }

    public virtual async Task<int> SaveDataTableAsync(string connectionStringName,
        DataTable? dataTable, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var columns = await GetTableColumnsFromDbAsync(
            connectionStringName, dataTable);
        if (columns != null && dataTable != null)
        {
            dataTable.PatchBoolColumns(columns);
        }

        var dbDataAdapter = await dapperContext.DataAdapterInitializer.InitializeDataAdapterAsync(dapperContext,
            connectionStringName, dataTable, conflictOption, rowUpdatedHandler);

        var dataSet = new DataSet();
        dataTable?.DataSet?.Tables.Remove(dataTable);

        if (dataTable != null)
        {
            dataSet.Tables.Add(dataTable);
#pragma warning disable CS8602
            var connection = dbDataAdapter.SelectCommand?.Connection;
#pragma warning restore CS8602
            var transaction = dapperContext.Transaction;
            if (connection != null && transaction != null)
            {
                transaction = dbDataAdapter.AddTransactionToDataAdapter(transaction);
            }

            var n = 0;
            SavingHandler? savingContainer = null;
            try
            {
                dapperContext.DatabaseModel.Logger?.LogInformation($"Saving table {dataTable.TableName}");
                if (logSavedRows)
                {
                    if (dapperContext.DatabaseModel.Logger != null)
                    {
                        dapperContext.DatabaseModel.DumpRowsInState(dataTable, DataRowState.Added);
                        dapperContext.DatabaseModel.DumpRowsInState(dataTable, DataRowState.Modified);
                    }
                }

                dataTable.PutNullOnEmptyValue();
                var changes = dataTable.GetChanges();
                var hasChanges = changes != null;
                if (hasChanges)
                {
                    savingContainer = new SavingHandler(changes?.Rows.Count??0, dapperContext.DatabaseModel.ProgressNotifier);
                    dapperContext.Factory.RowUpdating += savingContainer.Factory_RowUpdating;
                    dapperContext.Factory.RowUpdated += savingContainer.Factory_RowUpdated;
                }

                var cancelEventArgs = new CancelEventArgs();
                dapperContext.OnBeforeSaveTable(cancelEventArgs);
                if (!cancelEventArgs.Cancel)
                {
                    n = dbDataAdapter.Update(dataSet, dataTable.TableName);
                }

                dapperContext.DatabaseModel.Logger?.LogInformation($"Saved {n} rows for table {dataTable.TableName}");

                if (transaction != null)
                {
                    await transaction.CommitAsync();
                }

                dapperContext.Factory.RemoveAllEvents();
                return n;
            }
            catch (Exception e)
            {
                var message = $"Error saving data: {e.Message}";
                if (savingContainer is { Row: not null })
                {
                    message += $"\r{dapperContext.DatabaseModel.DumpRow(savingContainer.Row)}";
                }

                dapperContext.DatabaseModel.Logger?.LogError(e, message);
                if (transaction != null)
                {
                    await transaction.RollbackAsync();
                }

                var thisException = new DapperContextException(e);
                if (dapperContext.ThrowExceptions)
                {
                    throw thisException;
                }

                dapperContext.Exception = thisException;

                return -1;
            }
            finally
            {
                if (savingContainer != null)
                {
                    dapperContext.Factory.RowUpdated -= savingContainer.Factory_RowUpdated;
                    dapperContext.Factory.RowUpdating -= savingContainer.Factory_RowUpdating;
                }

                var commandBehaviorHelper = dapperContext.Behavior;
                if (commandBehaviorHelper != null &&
                    commandBehaviorHelper.CommandBehavior != CommandBehavior.CloseConnection && !dapperContext.Behavior.KeepOpen)
                {
                    connection?.CloseConnection();
                }
            }
        }

        return 0;
    }
}