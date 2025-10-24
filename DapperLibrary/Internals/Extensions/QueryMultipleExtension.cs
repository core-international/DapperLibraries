using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary;

internal static class QueryMultipleExtension
{
    public static SqlMapper.GridReader QueryMultipleWithDynamicParameters(this IDapperContext context, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryMultipleWithConnectionAndDynamicParametersAsync(context, context.ConnectionStringToRead, commandText, dynamicParameters,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static SqlMapper.GridReader QueryMultipleWithConnectionAndDynamicParameters(this IDapperContext context, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QueryMultipleWithConnectionAndDynamicParametersAsync(context, connectionStringName, commandText, dynamicParameters,
            transaction, commandTimeout, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static Task<SqlMapper.GridReader> QueryMultipleWithDynamicParametersAsync(this IDapperContext dapperContext, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QueryMultipleWithConnectionAndDynamicParametersAsync(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, dynamicParameters,
            transaction, commandTimeout, commandType);
    }

    public static Task<SqlMapper.GridReader> QueryMultipleWithConnectionAndDynamicParametersAsync(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        return DoQueryMultipleWithConnectionAndDynamicParametersAsync(dapperContext, connectionStringName, commandText, dynamicParameters, transaction, commandTimeout, commandType);
    }

    private static Task<SqlMapper.GridReader> DoQueryMultipleWithConnectionAndDynamicParametersAsync(this IDapperContext context, string connectionStringName,
        string? commandText, object? dynamicParameters, DbTransaction? transaction, int? commandTimeout, CommandType? commandType)
    {
        SqlMapper.GridReader value;
        return context.Runner.ExecuteAsync(() =>
        {
            commandType = context.CleanCommandType(commandType, ref commandText);
            var dbConnection = context.CreateConnection(connectionStringName);
            value = dbConnection.QueryMultiple(commandText, dynamicParameters, transaction, commandTimeout, commandType);
            return value;
        });
    }
}