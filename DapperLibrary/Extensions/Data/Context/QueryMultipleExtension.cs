using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static class QueryMultipleExtension
{
    public static SqlMapper.GridReader QueryMultiple(this DapperContext context, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return context.RunAsync(() => QueryMultipleWithConnectionAsync(context, context.ConnectionStringToRead, commandText, param,
            transaction, commandTimeout, commandType)).WaitForTask();
    }

    public static SqlMapper.GridReader QueryMultipleWithConnection(this DapperContext context, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return context.RunAsync(() => QueryMultipleWithConnectionAsync(context, connectionStringName, commandText, param,
            transaction, commandTimeout, commandType)).WaitForTask();
    }

    public static Task<SqlMapper.GridReader> QueryMultipleAsync(this DapperContext dapperContext, string commandText, object? param = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QueryMultipleWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, param,
            transaction, commandTimeout, commandType);
    }

    public static Task<SqlMapper.GridReader> QueryMultipleWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
        string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQueryMultipleWithConnectionAsync(dapperContext, connectionStringName, commandText, param, transaction, commandTimeout, commandType);
    }

    private static Task<SqlMapper.GridReader> DoQueryMultipleWithConnectionAsync(this DapperContext context, string connectionStringName,
        string commandText, object? param, DbTransaction? transaction, int? commandTimeout, CommandType? commandType)
    {
        SqlMapper.GridReader value;
        return context.RunAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            value = dbConnection.QueryMultiple(commandText, param, transaction, commandTimeout, commandType);
            return value;
        });
    }
}