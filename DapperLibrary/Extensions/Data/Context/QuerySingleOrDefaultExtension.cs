using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static class QuerySingleOrDefaultExtension
{
    public static T? QuerySingleOrDefault<T>(this DapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return context.RunAsync(() => QuerySingleOrDefaultWithConnectionAsync<T>(context, context.ConnectionStringToRead, commandText, param,
            transaction, commandTimeout, commandType)).WaitForTask();
    }

    public static T? QuerySingleOrDefaultWithConnection<T>(this DapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return context.RunAsync(() => QuerySingleOrDefaultWithConnectionAsync<T>(context, connectionStringName, commandText, param,
            transaction, commandTimeout, commandType)).WaitForTask();
    }

    public static Task<T?> QuerySingleOrDefaultAsync<T>(this DapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, commandTimeout, commandType);
    }

    public static Task<T?> QuerySingleOrDefaultWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, commandTimeout??int.MaxValue, commandType);
    }

    private static Task<T?> DoQuerySingleOrDefaultWithConnectionAsync<T>(this DapperContext context, string connectionStringName,
        string commandText, object? param, DbTransaction? transaction
        , int commandTimeout
        , CommandType? commandType)
    {
        T? value;
        return  context.RunAsync<T?>(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
#if NET35
                value = dbConnection.Query<T>(commandText, param, transaction, commandType??CommandType.Text).FirstOrDefault();
#else
            value = dbConnection.QuerySingleOrDefault<T>(commandText, param, transaction, commandTimeout, commandType);
#endif
            return value;
        });
    }
}