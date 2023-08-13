using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class QuerySingleExtension
{
    public static T QuerySingle<T>(this IDapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleWithConnectionAsync<T>(context, context.ConnectionStringToRead, commandText, param,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static T QuerySingleWithConnection<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleWithConnectionAsync<T>(context, connectionStringName, commandText, param,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<T> QuerySingleAsync<T>(this IDapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QuerySingleWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, commandTimeout, commandType);
    }

    public static Task<T> QuerySingleWithConnectionAsync<T>(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQuerySingleWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, commandType);
    }

    private static Task<T> DoQuerySingleWithConnectionAsync<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? param, DbTransaction? transaction, CommandType? commandType)
    {
        T value;
        return context.Runner.ExecuteAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T>(commandText, param, transaction, commandType ?? CommandType.Text).FirstOrDefault();
#else
            value = dbConnection.QuerySingle<T>(commandText, param, transaction, int.MaxValue, commandType);
#endif
            return value;
        });
    }
}