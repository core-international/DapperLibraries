using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using Dapper;

namespace DapperLibrary.DbContexts.WithDynamicParameters;

internal class WithDynamicParameters
{
    private readonly DapperContext dapperContext;

    public WithDynamicParameters(DapperContext dapperContext)
    {
        this.dapperContext = dapperContext;
    }

    public virtual IEnumerable<T>? Query<T>(string? commandText,
        object dynamicParameters, CommandType? commandType = null)
    {
        return dapperContext.WithDynamicParametersAndConnection.Query<T>(dapperContext.ConnectionStringToRead,
            commandText, dynamicParameters, commandType);
    }

    public virtual async Task<IEnumerable<T>?> QueryAsync<T>(string? commandText,
        object dynamicParameters, CommandType? commandType = null)
    {
        return await dapperContext.WithDynamicParametersAndConnection.QueryAsync<T>(
            dapperContext.ConnectionStringToRead, commandText, dynamicParameters, commandType);
    }

    public Task<IEnumerable<T>> QueryAsync<T>(string commandText,
        DbTransaction? transaction, object? dynamicParameters = null,
        bool buffered = true, CommandType? commandType = null)
    {
        return dapperContext.WithDynamicParametersAndConnection.DoQueryAsync<T>(
            dapperContext.ConnectionStringToRead,
            commandText, dynamicParameters, buffered, commandType);
    }

    public virtual T? QueryFirstOrDefault<T>(string? commandText,
        object dynamicParameters, CommandType? commandType = null)
    {
        return dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefault<T>(
            dapperContext.ConnectionStringToRead, commandText, dynamicParameters, commandType);
    }

    public virtual async Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText,
        object dynamicParameters, CommandType? commandType = null)
    {
        return await dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefaultAsync<T>(
            dapperContext.ConnectionStringToRead, commandText, dynamicParameters, commandType);
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(
        string connectionStringName, string commandText, object? dynamicParameters = null,
        CommandType? commandType = null)
    {
        return dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefaultAsync<T>(
            connectionStringName, commandText, dynamicParameters, dapperContext.Transaction, commandType);
    }

    public SqlMapper.GridReader? QueryMultiple(string commandText,
        object? dynamicParameters = null, CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            dapperContext.WithDynamicParametersAndConnection.QueryMultipleAsync(
                dapperContext.ConnectionStringToRead, commandText, dynamicParameters, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public Task<SqlMapper.GridReader> QueryMultipleAsync(string commandText,
        object? dynamicParameters = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return dapperContext.WithDynamicParametersAndConnection.QueryMultipleAsync(
            dapperContext.ConnectionStringToRead, commandText, dynamicParameters, commandType);
    }

    public T? QuerySingle<T>(string commandText, object? dynamicParameters = null,
        CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            dapperContext.WithDynamicParametersAndConnection.QuerySingleAsync<T>(
                dapperContext.ConnectionStringToRead, commandText, dynamicParameters, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public Task<T> QuerySingleAsync<T>(string commandText,
        object? dynamicParameters = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return dapperContext.WithDynamicParametersAndConnection.QuerySingleAsync<T>(
            dapperContext.ConnectionStringToRead, commandText, dynamicParameters, commandType);
    }

    public IEnumerable<T>? DoQuery<T>(string commandText,
        object? dynamicParameters = null, bool buffered = true, CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            dapperContext.WithDynamicParametersAndConnection.DoQueryAsync<T>(
                dapperContext.ConnectionStringToRead,
                commandText, dynamicParameters, buffered, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }
}