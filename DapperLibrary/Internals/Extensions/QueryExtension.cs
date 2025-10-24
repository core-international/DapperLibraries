using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary;

internal static class QueryExtension
{
    public static IEnumerable<T> QueryWithDynamicParameters<T>(this IDapperContext context, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryWithConnectionAndDynamicParametersAsync<T>(context, context.ConnectionStringToRead, commandText, dynamicParameters,
            transaction, buffered, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static IEnumerable<T> QueryWithConnectionAndDynamicParameters<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryWithConnectionAndDynamicParametersAsync<T>(context, connectionStringName, commandText, dynamicParameters,
            transaction, buffered, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<IEnumerable<T>> QueryWithDynamicParametersAsync<T>(this IDapperContext dapperContext, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QueryWithConnectionAndDynamicParametersAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, dynamicParameters,
            transaction, buffered, commandTimeout, commandType);
    }

    public static Task<IEnumerable<T>> QueryWithConnectionAndDynamicParametersAsync<T>(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, bool buffered=true, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQueryWithConnectionAndDynamicParametersAsync<T>(dapperContext, connectionStringName, commandText, dynamicParameters, transaction, buffered, commandTimeout, commandType);
    }

    internal static Task<IEnumerable<T>> DoQueryWithConnectionAndDynamicParametersAsync<T>(this IDapperContext context,
        string connectionStringName,
        string commandText, object? dynamicParameters, DbTransaction? transaction, bool buffered, int? commandTimeout,
        CommandType? commandType)
    {
        IEnumerable<T> value;
        return context.Runner.ExecuteAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            value = dbConnection.Query<T>(commandText, dynamicParameters, transaction, buffered, commandTimeout, commandType ?? CommandType.Text);
            return value;
        });
    }
}