using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;
#if NET35
#endif

namespace DapperLibrary;

internal static class QuerySingleExtension
{
    public static T QuerySingleWithDynamicParameters<T>(this IDapperContext context, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleWithConnectionWithDynamicParametersAsync<T>(context, context.ConnectionStringToRead, commandText, dynamicParameters,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static T QuerySingleWithConnectionAndDynamicParameters<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleWithConnectionWithDynamicParametersAsync<T>(context, connectionStringName, commandText, dynamicParameters,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<T> QuerySingleWithDynamicParametersAsync<T>(this IDapperContext dapperContext, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QuerySingleWithConnectionWithDynamicParametersAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, dynamicParameters,
            transaction, commandTimeout, commandType);
    }

    public static Task<T> QuerySingleWithConnectionWithDynamicParametersAsync<T>(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQuerySingleWithConnectionWithDynamicParametersAsync<T>(dapperContext, connectionStringName, commandText, dynamicParameters, transaction, commandType);
    }

    private static Task<T> DoQuerySingleWithConnectionWithDynamicParametersAsync<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? dynamicParameters, DbTransaction? transaction, CommandType? commandType)
    {
        T value;
        return context.Runner.ExecuteAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T>(commandText, dynamicParameters, transaction, commandType ?? CommandType.Text).FirstOrDefault();
#else
            value = dbConnection.QuerySingle<T>(commandText, dynamicParameters, transaction, int.MaxValue, commandType);
#endif
            return value;
        });
    }
}