using System.Data;
using System.Data.Common;
#if NET35 
using System.Linq;
#endif
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class QuerySingleOrDefaultExtension
{
    public static T? QuerySingleOrDefault<T>(this IDapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleOrDefaultWithConnectionAsync<T>(context, context.ConnectionStringToRead, commandText, param,
            transaction, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static T? QuerySingleOrDefaultWithConnection<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleOrDefaultWithConnectionAsync<T>(context, connectionStringName, commandText, param,
            transaction, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<T?> QuerySingleOrDefaultAsync<T>(this IDapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, commandType);
    }

    public static Task<T?> QuerySingleOrDefaultWithConnectionAsync<T>(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, CommandType? commandType = null)
    {
        return DoQuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, commandType);
    }

    private static Task<T?> DoQuerySingleOrDefaultWithConnectionAsync<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? param, DbTransaction? transaction, CommandType? commandType)
    {
        T? value;
        return  context.Runner.ExecuteAsync<T?>(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T>(commandText, param, transaction, commandType??CommandType.Text).FirstOrDefault();
#else
            value = dbConnection.QuerySingleOrDefault<T>(commandText, param, transaction, int.MaxValue,  commandType);
#endif
            return value;
        });
    }
}