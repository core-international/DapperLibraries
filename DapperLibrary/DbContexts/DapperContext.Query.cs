using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
#if NET35
using System.Linq;
#endif
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.Data;
using DapperLibrary.Statements;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual IEnumerable<T>? QueryWithConnectionUsingDynamicParameters<T>(string connectionStringName, string? commandText,
        object? dynamicParameters, CommandType? commandType = null, ILogger? logger = null)
    {
        var runAsync = Runner.ExecuteAsync(() =>
            QueryWithConnectionUsingDynamicParametersAsync<T>(connectionStringName, commandText, dynamicParameters!, commandType, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<IEnumerable<T>?> QueryWithConnectionUsingDynamicParametersAsync<T>(string connectionStringName,
        string? commandText, object? dynamicParameters, CommandType? commandType = null, ILogger? logger = null)
    {
        commandType = this.CleanCommandType(commandType, ref commandText);
        IEnumerable<T>? result;
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
#if NET45_OR_GREATER || NETSTANDARD
            result = await dbConnection.QueryAsync<T>(commandText, dynamicParameters ?? new object(), Transaction, null, commandType);
#else
#if NET40
            result = dbConnection.Query<T>(commandText, dynamicParameters ?? new object(), Transaction, false, null, commandType);
#else
            result = dbConnection.Query<T>(commandText, dynamicParameters ?? new object(), Transaction, commandType ?? CommandType.Text);
#endif
#endif
        }
        catch (Exception e)
        {
            logger?.Log(LogLevel.Error, e, "Error in QueryWithConnectionAsync");
            var thisException = new DapperContextException(e);
            if (ThrowExceptions)
            {
                throw thisException;
            }

            Exception = thisException;

            result = null;
        }

        return result;
    }

    public virtual T? QueryFirstOrDefaultWithConnectionUsingDynamicParameters<T>(string connectionStringName, string? commandText,
        object? dynamicParameters, CommandType? commandType = null, ILogger? logger = null)
    {
        var runAsync = Runner.ExecuteAsync(() =>
            QueryFirstOrDefaultWithConnectionUsingDynamicParametersAsync<T>(connectionStringName, commandText, dynamicParameters!, commandType, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<T?> QueryFirstOrDefaultWithConnectionUsingDynamicParametersAsync<T>(string connectionStringName,
        string? commandText, object? values, CommandType? commandType = null, ILogger? logger = null)
    {
        T? result;
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
#if NET45_OR_GREATER || NETSTANDARD
            result = await dbConnection.QueryFirstOrDefaultAsync<T>(commandText, values ?? new object(), Transaction, commandType: commandType);
#else
#if NET40_OR_GREATER
            result = dbConnection.QueryFirstOrDefault<T>(commandText, values ?? new object(), Transaction, commandType: commandType);
#else
            var enumerable = dbConnection.Query<T>(commandText, values ?? new object(), Transaction);
            result = enumerable.FirstOrDefault();
            (enumerable as IDisposable)?.Dispose();
#endif
#endif
        }
        catch (Exception e)
        {
            logger?.Log(LogLevel.Error, e, "Error in QueryWithConnectionAsync");
            var thisException = new DapperContextException(e);
            if (ThrowExceptions)
            {
                throw thisException;
            }

            Exception = thisException;

            result = default;
        }

        return result;
    }
}