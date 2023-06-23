using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static class QueryExtension
{
    public static IEnumerable<T> Query<T>(this DapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
    {
        return context.RunAsync(() => QueryWithConnectionAsync<T>(context, context.ConnectionStringToRead, commandText, param,
            transaction, buffered, commandTimeout, commandType)).WaitForTask();
    }

    public static IEnumerable<T> QueryWithConnection<T>(this DapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return context.RunAsync(() => QueryWithConnectionAsync<T>(context, connectionStringName, commandText, param,
            transaction, buffered, commandTimeout, commandType)).WaitForTask();
    }

    public static Task<IEnumerable<T>> QueryAsync<T>(this DapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QueryWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, buffered, commandTimeout, commandType);
    }

    public static Task<IEnumerable<T>> QueryWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, bool buffered=true, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQueryWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, buffered, commandTimeout, commandType);
    }

    private static Task<IEnumerable<T>> DoQueryWithConnectionAsync<T>(this DapperContext context,
        string connectionStringName,
        string commandText, object? param, DbTransaction? transaction, bool buffered, int? commandTimeout,
        CommandType? commandType)
    {
        IEnumerable<T> value;
        return context.RunAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            value = dbConnection.Query<T>(commandText, param, transaction, buffered, commandTimeout, commandType ?? CommandType.Text);
            return value;
        });
    }
}