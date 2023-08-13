using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class QueryExtension
{
    public static IEnumerable<T> Query<T>(this IDapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryWithConnectionAsync<T>(context, context.ConnectionStringToRead, commandText, param,
            transaction, buffered, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static IEnumerable<T> QueryWithConnection<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryWithConnectionAsync<T>(context, connectionStringName, commandText, param,
            transaction, buffered, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<IEnumerable<T>> QueryAsync<T>(this IDapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QueryWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, buffered, commandTimeout, commandType);
    }

    public static Task<IEnumerable<T>> QueryWithConnectionAsync<T>(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, bool buffered=true, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQueryWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, buffered, commandTimeout, commandType);
    }

    internal static Task<IEnumerable<T>> DoQueryWithConnectionAsync<T>(this IDapperContext context,
        string connectionStringName,
        string commandText, object? param, DbTransaction? transaction, bool buffered, int? commandTimeout,
        CommandType? commandType)
    {
        IEnumerable<T> value;
        return context.Runner.ExecuteAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            value = dbConnection.Query<T>(commandText, param, transaction, buffered, commandTimeout, commandType ?? CommandType.Text);
            return value;
        });
    }
}