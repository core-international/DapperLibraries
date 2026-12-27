using DapperLibrary.Data;
using DapperLibrary.Data.Statements;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts.WithDynamicParameters;

internal class WithConnection
{
    private readonly DapperContext dapperContext;

    public WithConnection(DapperContext dapperContext)
    {
        this.dapperContext = dapperContext;
    }

    public virtual DbDataReader? GetDataReader(string connectionStringName, CommandBehavior behavior, string? commandText,
        CommandType commandType, params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            dapperContext.ConnectionOperations.GetDataReaderAsync(connectionStringName, behavior, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public async Task<int> CreateOrEmptyOriginalAndSaveTableAsync(DataTable? table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, string where, object?[] values,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        if (addDateSuffix)
        {
            table?.TableName += DateTime.Now.ToString("yyyyMMdd_hhmmss");
        }

        if (table != null)
        {
            var dataTable = table.CloneWithName();
            var list = table.PrimaryKey.Select(p => p.ColumnName).ToList() ??
                       new List<string>();
            if (dataTable != null)
            {
                dataTable.PrimaryKey =
                    dataTable.Columns.Cast<DataColumn>().Where(c =>
                        list.Contains(c.ColumnName)).ToArray();
                dataTable.LoadTableAsInsert(table.ToDataReader());

                await CreateOrEmptyTableAsync(connectionStringName, dataTable,
                    primaryKeySize, emptyTable, where, values);
                if (rowPreProcessor != null)
                {
                    dapperContext.DatabaseModel.Logger?.LogInformation(
                        $"Generating new UUIDs for table {dataTable.TableName}.");

                    await rowPreProcessor.PreProcessBeforeSaveAsync(dataTable, dapperContext,
                        connectionStringName);
                }

                var saveDataTable = await dapperContext.SaveChangesInDataTableAsync(connectionStringName,
                    conflictOption, dataTable);

                return saveDataTable;
            }
        }

        return 0;
    }

    public async Task<bool> CreateOrEmptyTableAsync(string connectionStringName,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, string where, object?[] values)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            await dbConnection.OpenConnectionAsync(dapperContext.Runner);
            var dbCommand = dbConnection.CreateCommand();
            if (dapperContext.CommandTimeout != null)
            {
                dbCommand.CommandTimeout = dapperContext.CommandTimeout.Value;
            }
            dbCommand.Transaction = dapperContext.Transaction;
            if (!await dbConnection.TableExistsAsync(dataTable?.TableName ?? string.Empty, dapperContext.Runner))
            {
                await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, dapperContext.DatabaseModel,
                    dapperContext.PauseExecution, dapperContext.Runner, dapperContext.DatabaseModel.Logger);
            }
            else if (emptyTable)
            {
                await dbCommand.EmptyDataTableAsync(dapperContext.DatabaseModel, dapperContext.ParameterModel,
                    dataTable?.TableName ?? string.Empty, where, dapperContext.PauseExecution, dapperContext.Runner,
                    values);
            }

            return true;
        }
        catch (Exception e)
        {
            dapperContext.DatabaseModel.Logger?.LogError(e, e.Message);

            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return false;
        }
    }
}