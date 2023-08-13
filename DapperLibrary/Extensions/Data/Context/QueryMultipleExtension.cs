using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class QueryMultipleExtension
{
    public static SqlMapper.GridReader QueryMultiple(this IDapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryMultipleWithConnectionAsync(context, context.ConnectionStringToRead, commandText, param,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static SqlMapper.GridReader QueryMultipleWithConnection(this IDapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryMultipleWithConnectionAsync(context, connectionStringName, commandText, param,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<SqlMapper.GridReader> QueryMultipleAsync(this IDapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QueryMultipleWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, commandTimeout, commandType);
    }

    public static Task<SqlMapper.GridReader> QueryMultipleWithConnectionAsync(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQueryMultipleWithConnectionAsync(dapperContext, connectionStringName, commandText, param, transaction, commandTimeout, commandType);
    }

    private static Task<SqlMapper.GridReader> DoQueryMultipleWithConnectionAsync(this IDapperContext context, string connectionStringName,
        string commandText, object? param, DbTransaction? transaction, int? commandTimeout, CommandType? commandType)
    {
        SqlMapper.GridReader value;
        return context.Runner.ExecuteAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            value = dbConnection.QueryMultiple(commandText, param, transaction, commandTimeout, commandType);
            return value;
        });
    }
}