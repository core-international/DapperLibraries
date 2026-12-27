using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{
    public int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = Save(value, tableName, commandText);
            n += r;
        }

        return n;
    }

    public int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters,
        string? tableName = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = parent.Runner.ExecuteAsync(() =>
            SaveEnumerableUsingCommandTextAsync(values, commandText, values, tableName));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public async Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = await SaveAsync(value, tableName, commandText);
            n += r;
        }

        return n;
    }

    public Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText,
        object? parameters, string? tableName = null)
    {
        if (parent.ConnectionStrings != null)
        {
            return SaveEnumerableUsingCommandTextAsync(
                parent.ConnectionStrings.Current.ConnectionString, values, commandText, parameters, tableName);
        }

        throw new InvalidOperationException(
            "The context has no ConnectionStrings collection, so the current connection string cannot be resolved.");
    }

    public int SaveEnumerable<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                Save(connectionStringName, value, tableName, commandText);
            n += r;
        }

        return n;
    }

    public int SaveEnumerableUsingCommandText<T>(string connectionStringName, 
        IEnumerable<T> values, string commandText, object? parameters, string? tableName = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = parent.Runner.ExecuteAsync(() =>
            SaveEnumerableUsingCommandTextAsync(connectionStringName, values, commandText, 
                values, tableName));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public async Task<int> SaveEnumerableAsync<T>(string connectionStringName, 
        IEnumerable<T> values, string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                await SaveAsync(connectionStringName, value, tableName, commandText);
            n += r;
        }

        return n;
    }

    public async Task<int> SaveEnumerableUsingCommandTextAsync<T>(string connectionStringName,
        IEnumerable<T> values, string commandText, object? parameters, string? tableName = null)
    {
        var queryAsync = await 
            parent.WithDynamicParametersAndConnection.QueryAsync<T>(
                connectionStringName, commandText, parameters, CommandType.Text);
        var originalTable = 
            queryAsync?.ToDataTable();
        if (originalTable == null)
        {
            throw new InvalidOperationException(
                $"The query for '{tableName}' returned no result set, so the enumerable cannot be saved.");
        }

        originalTable.TableName = tableName;

        var updatedTable = values.ToDataTable(tableName);
        var (n, primaryKeys) = await parent.DeleteMissingRowsFromOriginalTableAsync(
            originalTable, updatedTable, tableName);
        return await parent.ProcessUpdatedAndInsertedRowsAsync(originalTable, updatedTable, tableName, 
            primaryKeys, n);
    }

}