using Dapper;
using DapperLibrary.Data.Statements;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
#if NET35
using System.Linq;
#endif

namespace DapperLibrary.DbContexts.WithDynamicParameters;

internal class WithDynamicParametersAndConnection
{
    private readonly DapperContext dapperContext;

    public WithDynamicParametersAndConnection(DapperContext dapperContext)
    {
        this.dapperContext = dapperContext;
    }

    public Task<IEnumerable<T>> DoQueryAsync<T>(string connectionStringName, string commandText,
        object? dynamicParameters,
        DbTransaction? transaction, bool buffered, int? commandTimeout, CommandType? commandType)
    {
        IEnumerable<T> value;
        return dapperContext.Runner.ExecuteAsync(() =>
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            value = dbConnection.Query<T>(commandText, dynamicParameters, transaction, buffered,
                commandTimeout, commandType ?? CommandType.Text);
            return value;
        });
    }

    public Task<IEnumerable<T>> DoQueryAsync<T>(string connectionStringName,
        string commandText, object? dynamicParameters = null,
        bool buffered = true, CommandType? commandType = null)
    {
        return DoQueryAsync<T>(connectionStringName,
            commandText, dynamicParameters, dapperContext.Transaction, buffered,
            dapperContext.CommandTimeout,
            commandType);
    }

    public Task<SqlMapper.GridReader> DoQueryMultipleAsync(string connectionStringName,
        string? commandText, DynamicParameters? dynamicParameters, int? commandTimeout)
    {
        return dapperContext.Runner.ExecuteAsync(() =>
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            var commandType = dapperContext.CleanCommandType(CommandType.Text, ref commandText);
            return dbConnection.QueryMultiple(commandText, dynamicParameters, null, commandTimeout, commandType);
        });
    }

    public Task<SqlMapper.GridReader> DoQueryMultipleAsync(string connectionStringName,
        string? commandText, object? dynamicParameters,
        DbTransaction? transaction, int? commandTimeout, CommandType? commandType)
    {
        SqlMapper.GridReader value;
        return dapperContext.Runner.ExecuteAsync(() =>
        {
            commandType = dapperContext.CleanCommandType(commandType, ref commandText);
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            value = dbConnection.QueryMultiple(commandText, dynamicParameters, transaction,
                commandTimeout, commandType);
            return value;
        });
    }

    public Task<T> DoQuerySingleAsync<T>(
        string connectionStringName, string commandText,
        object? dynamicParameters, DbTransaction? transaction, CommandType? commandType)
    {
        T value;
        return dapperContext.Runner.ExecuteAsync(() =>
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T>(commandText, dynamicParameters, transaction, 
                commandType ?? CommandType.Text).FirstOrDefault();
#else
            value = dbConnection.QuerySingle<T>(commandText, dynamicParameters, transaction,
                int.MaxValue, commandType);
#endif
            return value;
        });
    }

    public virtual IEnumerable<T>? Query<T>(string connectionStringName,
        string? commandText, object? dynamicParameters, CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            QueryAsync<T>(connectionStringName, commandText, dynamicParameters, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public IEnumerable<T>? Query<T>(string connectionStringName,
        string commandText, DbTransaction? transaction, object? dynamicParameters = null,
        bool buffered = true, CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            DoQueryAsync<T>(connectionStringName, commandText,
                dynamicParameters, buffered, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<IEnumerable<T>?> QueryAsync<T>(string connectionStringName,
        string? commandText, object? dynamicParameters, CommandType? commandType = null)
    {
        commandType = dapperContext.CleanCommandType(commandType, ref commandText);
        IEnumerable<T>? result;
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            await dbConnection.OpenConnectionAsync(dapperContext.Runner);
#if NET45_OR_GREATER || NETSTANDARD
            result =
                await dbConnection.QueryAsync<T>(commandText, dynamicParameters ?? new object(),
                    dapperContext.Transaction, null, commandType);
#elif NET40
            result =
                dbConnection.Query<T>(commandText, dynamicParameters ?? new object(), dapperContext.Transaction, false,
                    null, commandType);
#else
            result = dbConnection.Query<T>(commandText, dynamicParameters ?? new object(), dapperContext.Transaction,
                commandType ?? CommandType.Text);
#endif
        }
        catch (Exception e)
        {
            dapperContext.DatabaseModel.Logger?.Log(LogLevel.Error, e, "Error in QueryAsync");
            var thisException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw thisException;
            }

            dapperContext.Exception = thisException;

            result = null;
        }

        return result;
    }

    public T? QueryFirstOrDefaule<T>(string connectionStringName,
        string commandText, object? dynamicParameters = null,
        CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            QueryFirstOrDefaultAsync<T>(
                connectionStringName, commandText, dynamicParameters, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual T? QueryFirstOrDefault<T>(string connectionStringName, string? commandText,
        object? dynamicParameters, CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            QueryFirstOrDefaultAsync<T>(connectionStringName, commandText, dynamicParameters!, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<T?> QueryFirstOrDefaultAsync<T>(string connectionStringName,
        string? commandText, object values, CommandType? commandType = null)
    {
        T? result;
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            await dbConnection.OpenConnectionAsync(dapperContext.Runner);
#if NET45_OR_GREATER || NETSTANDARD
            result =
                await dbConnection.QueryFirstOrDefaultAsync<T>(commandText, values ?? new object(),
                    dapperContext.Transaction, commandType: commandType);
#else
#if NET40_OR_GREATER
            result =
                dbConnection.QueryFirstOrDefault<T>(commandText, values ?? new object(), dapperContext.Transaction,
                    commandType: commandType);
#else
            var enumerable = dbConnection.Query<T>(commandText, values ?? new object(), dapperContext.Transaction);
            result = enumerable.FirstOrDefault();
            (enumerable as IDisposable)?.Dispose();
#endif
#endif
        }
        catch (Exception e)
        {
            dapperContext.DatabaseModel.Logger?.Log(LogLevel.Error, e, "Error in QueryAsync");
            var thisException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw thisException;
            }

            dapperContext.Exception = thisException;

            result = default;
        }

        return result;
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(
        string connectionStringName, string commandText,
        object? dynamicParameters, DbTransaction? transaction, CommandType? commandType = null)
    {
        T? value;
        return dapperContext.Runner.ExecuteAsync(() =>
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T?>(commandText, dynamicParameters, transaction, 
                commandType ?? CommandType.Text).FirstOrDefault();
#else
            value = dbConnection.QueryFirstOrDefault<T?>(commandText, dynamicParameters,
                transaction, int.MaxValue, commandType);
#endif
            return value;
        });
    }

    public SqlMapper.GridReader? QueryMultiple(string connectionStringName, string commandText,
        object? dynamicParameters = null,
        int? commandTimeout = null, CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            QueryMultipleAsync(connectionStringName,
                commandText, dynamicParameters, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public Task<SqlMapper.GridReader> QueryMultipleAsync(string connectionStringName,
        string commandText, object? dynamicParameters = null,
        CommandType? commandType = null)
    {
        return DoQueryMultipleAsync(connectionStringName,
            commandText, dynamicParameters, dapperContext.Transaction, dapperContext.CommandTimeout, commandType);
    }

    public T? QuerySingle<T>(string connectionStringName,
        string commandText, object? dynamicParameters = null,
        CommandType? commandType = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            QuerySingleAsync<T>(connectionStringName,
                commandText, dynamicParameters, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public Task<T> QuerySingleAsync<T>(string connectionStringName,
        string commandText, object? dynamicParameters = null, CommandType? commandType = null)
    {
        return DoQuerySingleAsync<T>(connectionStringName,
            commandText, dynamicParameters, dapperContext.Transaction, commandType);
    }

    public T? QueryFirstOrDefault<T>(string connectionStringName, string commandText,
        CommandType? commandType = null, object? dynamicParameters = null)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            QueryFirstOrDefaultAsync<T>(connectionStringName, commandText, commandType, dynamicParameters));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(string connectionStringName, string commandText,
        CommandType? commandType = null,
        object? dynamicParameters = null)
    {
        T? value;
        return dapperContext.Runner.ExecuteAsync<T?>(() =>
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T>(commandText, dynamicParameters, dapperContext.Transaction,
                commandType ?? CommandType.Text).FirstOrDefault();
#else
            value =
                dbConnection.QueryFirstOrDefault<T>(commandText, dynamicParameters, dapperContext.Transaction,
                    dapperContext.CommandTimeout, commandType);
#endif
            return value;
        });
    }
}