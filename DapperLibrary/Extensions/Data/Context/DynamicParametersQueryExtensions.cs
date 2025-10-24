using System.Collections.Generic;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class DynamicParametersQueryExtensions
{
    public static IEnumerable<T>? Query<T>(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryUsingDynamicParameters<T>(commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static Task<IEnumerable<T>?> QueryAsync<T>(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryUsingDynamicParametersAsync<T>(commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static T? QueryFirstOrDefault<T>(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultUsingDynamicParameters<T>(commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static Task<T?> QueryFirstOrDefaultAsync<T>(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultUsingDynamicParametersAsync<T>(commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static T? QuerySingle<T>(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QuerySingleWithDynamicParameters<T?>(commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static Task<T?> QuerySingleAsync<T>(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QuerySingleWithDynamicParametersAsync<T?>(commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static T? QueryFirstOrDefaultWithConnection<T>(this IDapperContext context, string connectionStringName,
        string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultWithConnectionUsingDynamicParameters<T>(connectionStringName, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static Task<T?> QueryFirstOrDefaultWithConnectionAsync<T>(this IDapperContext context,
        string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultWithConnectionUsingDynamicParametersAsync<T>(connectionStringName, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static T? QuerySingleWithConnection<T>(this IDapperContext context, string connectionStringName,
        string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue= ((DapperContext)context).QuerySingleWithConnectionAndDynamicParameters<T?>(connectionStringName, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static Task<T?> QuerySingleWithConnectionAsync<T>(this IDapperContext context,
        string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultWithConnectionAsync<T>(connectionStringName, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static IEnumerable<T>? QueryWithConnection<T>(this IDapperContext context, string connectionStringName,
        string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryWithConnectionUsingDynamicParameters<T>(connectionStringName, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public static Task<IEnumerable<T>?> QueryWithConnectionAsync<T>(this IDapperContext context,
        string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryWithConnectionUsingDynamicParametersAsync<T>(connectionStringName, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }
}