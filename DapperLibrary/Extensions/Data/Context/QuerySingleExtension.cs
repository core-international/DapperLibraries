using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static class QuerySingleExtension
{
    public static T QuerySingle<T>(this DapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return context.RunAsync(() => QuerySingleWithConnectionAsync<T>(context, context.ConnectionStringToRead, commandText, param,
            transaction, commandTimeout, commandType)).WaitForTask();
    }

    public static T QuerySingleWithConnection<T>(this DapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return context.RunAsync(() => QuerySingleWithConnectionAsync<T>(context, connectionStringName, commandText, param,
            transaction, commandTimeout, commandType)).WaitForTask();
    }

    public static Task<T> QuerySingleAsync<T>(this DapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QuerySingleWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, commandTimeout, commandType);
    }

    public static Task<T> QuerySingleWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQuerySingleWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, commandTimeout??int.MaxValue, commandType);
    }

    private static Task<T> DoQuerySingleWithConnectionAsync<T>(this DapperContext context, string connectionStringName,
        string commandText, object? param, DbTransaction? transaction
        , int commandTimeout
        , CommandType? commandType)
    {
        T value;
        return context.RunAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T>(commandText, param, transaction, commandType ?? CommandType.Text).FirstOrDefault();
#else
                value = dbConnection.QuerySingle<T>(commandText, param, transaction, commandTimeout, commandType);
#endif
            return value;
        });
    }
}