using System;
using System.Collections.Generic;
using System.Data;
#if NET35
using System.Linq;
#endif
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.Statements;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual IEnumerable<T>? QueryWithConnection<T>(string connectionStringName, string? commandText,
        object values, CommandType? commandType = null, ILogger? logger = null)
    {
#if NET40_OR_GREATER || NETSTANDARD
        (commandText, commandType) = this.UseDynamicParameter(commandText ?? string.Empty, values, commandType);
#endif
        var runAsync = Runner.ExecuteAsync(() =>
            QueryWithConnectionAsync<T>(connectionStringName, commandText, values!, commandType, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<IEnumerable<T>?> QueryWithConnectionAsync<T>(string connectionStringName,
        string? commandText, object values, CommandType? commandType = null, ILogger? logger = null)
    {
        IEnumerable<T>? result;
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
#if NET40_OR_GREATER || NETSTANDARD
            (commandText, commandType) = this.UseDynamicParameter(commandText ?? string.Empty, values, commandType);
#endif
#if NET45_OR_GREATER || NETSTANDARD
            result = await dbConnection.QueryAsync<T>(commandText, values ?? new object(), Transaction, commandType: commandType);
#else
#if NET40
            result = dbConnection.Query<T>(commandText, values ?? new object(), Transaction, commandType: commandType);
#else
            result = dbConnection.Query<T>(commandText,values?? new object(),Transaction);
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

    public virtual T? QueryFirstOrDefaultWithConnection<T>(string connectionStringName, string? commandText,
        object values, CommandType? commandType = null, ILogger? logger = null)
    {
#if NET40_OR_GREATER || NETSTANDARD
        (commandText, commandType) = this.UseDynamicParameter(commandText ?? string.Empty, values, commandType);
#endif
        var runAsync = Runner.ExecuteAsync(() =>
            QueryFirstOrDefaultWithConnectionAsync<T>(connectionStringName, commandText, values!, commandType, logger));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<T?> QueryFirstOrDefaultWithConnectionAsync<T>(string connectionStringName,
        string? commandText, object values, CommandType? commandType = null, ILogger? logger = null)
    {
        T? result;
        try
        {
            var dbConnection = CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, Runner);
#if NET40_OR_GREATER || NETSTANDARD
            (commandText, commandType) = this.UseDynamicParameter(commandText ?? string.Empty, values, commandType);
#endif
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