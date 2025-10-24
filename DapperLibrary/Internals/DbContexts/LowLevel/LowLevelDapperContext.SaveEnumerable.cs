using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using DapperLibrary.Data.Context;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{
    public int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = Save(value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

    public int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null,
        ILogger? logger = null)
    {
        var runAsync = parent.Runner.ExecuteAsync(() =>
            SaveEnumerableUsingCommandTextAsync(values, commandText, values, tableName, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public async Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = await SaveAsync(value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

    public Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText, object? parameters,
        string? tableName = null, ILogger? logger = null)
    {
        if (parent.ConnectionString != null)
        {
            return SaveEnumerableUsingCommandTextWithConnectionAsync(parent.ConnectionString.Current.ConnectionString, values, commandText, parameters,
                tableName, logger);
        }

        throw new InvalidOperationException();
    }

    public int SaveEnumerableWithConnection<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                SaveWithConnection(connectionStringName, value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

    public int SaveEnumerableUsingCommandTextWithConnection<T>(string connectionStringName, IEnumerable<T> values, string commandText,
        object? parameters, string? tableName = null, ILogger? logger = null)
    {
        var runAsync = parent.Runner.ExecuteAsync(() =>
            SaveEnumerableUsingCommandTextWithConnectionAsync(connectionStringName, values, commandText, values, tableName, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public async Task<int> SaveEnumerableWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null, ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                await SaveWithConnectionAsync(connectionStringName, value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

    public async Task<int> SaveEnumerableUsingCommandTextWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string commandText, object? parameters, string? tableName = null, ILogger? logger = null)
    {
        var originalTable = (await parent.QueryWithConnectionUsingDynamicParametersAsync<T>(connectionStringName, commandText, parameters,
            CommandType.Text,
            logger))?.ToDataTable();
        if (originalTable == null)
        {
            throw new InvalidOperationException();
        }

        originalTable.TableName = tableName;

        var updatedTable = values.ToDataTableAndSetTableName(tableName);
        var (n, primaryKeys) = await parent.DeleteMissingRowsFromOriginalTableAsync(originalTable, updatedTable, tableName);
        return await parent.ProcessUpdatedAndInsertedRowsAsync(originalTable, updatedTable, tableName, primaryKeys: primaryKeys, n: n);
    }

}