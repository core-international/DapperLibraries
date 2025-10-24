using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;
#if NET35 
using System.Linq;
#endif

namespace DapperLibrary.Data.Context;

public static class QuerySingleOrDefaultExtension
{
    public static T? QuerySingleOrDefault<T>(this IDapperContext context, string commandText, object[] values,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QuerySingleOrDefaultWithConnectionUsingDynamicParameters<T>(
            context.ConnectionString.Current.ConnectionString, commandText, parameters, transaction, commandTimeout, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static T? QuerySingleOrDefaultWithConnection<T>(this IDapperContext context, string connectionStringName,
        string commandText, object[] values, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QuerySingleOrDefaultWithConnectionUsingDynamicParameters<T>(
            context.ConnectionString.Current.ConnectionString, commandText, parameters, transaction, commandTimeout, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static async Task<T?> QuerySingleOrDefaultAsync<T>(this IDapperContext context, string commandText, object[] values,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = await ((DapperContext)context).QuerySingleOrDefaultWithConnectionUsingDynamicParametersAsync<T>(
            context.ConnectionString.Current.ConnectionString, commandText, parameters, transaction, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static async Task<T?> QuerySingleOrDefaultWithConnectionAsync<T>(this IDapperContext context, string connectionStringName,
        string commandText, object[] values, DbTransaction? transaction = null, CommandType? commandType = null)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = await((DapperContext)context).QuerySingleOrDefaultWithConnectionUsingDynamicParametersAsync<T>(
            context.ConnectionString.Current.ConnectionString, commandText, parameters, transaction, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    internal static T? QuerySingleOrDefaultUsingDynamicParameters<T>(this IDapperContext context, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleOrDefaultWithConnectionUsingDynamicParametersAsync<T>(context, context.ConnectionStringToRead, commandText, dynamicParameters,
            transaction, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    internal static T? QuerySingleOrDefaultWithConnectionUsingDynamicParameters<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, int? commandTimeout = null,
        CommandType? commandType = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => QuerySingleOrDefaultWithConnectionUsingDynamicParametersAsync<T>(context, connectionStringName, commandText, dynamicParameters,
            transaction, commandType));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    internal static Task<T?> QuerySingleOrDefaultUsingDynamicParametersAsync<T>(this IDapperContext dapperContext, string commandText, object? dynamicParameters = null,
        DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
    {
        return QuerySingleOrDefaultWithConnectionUsingDynamicParametersAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
            commandText, dynamicParameters,
            transaction, commandType);
    }

    internal static Task<T?> QuerySingleOrDefaultWithConnectionUsingDynamicParametersAsync<T>(this IDapperContext dapperContext, string connectionStringName,
        string commandText, object? dynamicParameters = null, DbTransaction? transaction = null, CommandType? commandType = null)
    {
        return DoQuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, dynamicParameters, transaction, commandType);
    }

    private static Task<T?> DoQuerySingleOrDefaultWithConnectionAsync<T>(this IDapperContext context, string connectionStringName,
        string commandText, object? dynamicParameters, DbTransaction? transaction, CommandType? commandType)
    {
        T? value;
        return  context.Runner.ExecuteAsync<T?>(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
#if NET35
            value = dbConnection.Query<T>(commandText, dynamicParameters, transaction, commandType??CommandType.Text).FirstOrDefault();
#else
            value = dbConnection.QuerySingleOrDefault<T>(commandText, dynamicParameters, transaction, int.MaxValue,  commandType);
#endif
            return value;
        });
    }
}