using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class DynamicParametersQueryWithCommandTypeExtensions
{
    public static IEnumerable<T>? QueryWithCommandType<T>(this IDapperContext context, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryUsingDynamicParameters<T>(commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<IEnumerable<T>?> QueryWithCommandTypeAsync<T>(this IDapperContext context, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryUsingDynamicParametersAsync<T>(commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static T? QueryFirstOrDefaultWithCommandType<T>(this IDapperContext context, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultUsingDynamicParameters<T>(commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<T?> QueryFirstOrDefaultWithCommandTypeAsync<T>(this IDapperContext context, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultUsingDynamicParametersAsync<T>(commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static T? QuerySingleWithCommandType<T>(this IDapperContext context, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QuerySingleWithDynamicParameters<T?>(commandText, parameters, commandType:commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<T?> QuerySingleWithCommandTypeAsync<T>(this IDapperContext context, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QuerySingleWithDynamicParametersAsync<T?>(commandText, parameters, commandType: commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static T? QueryFirstOrDefaultWithConnectionAndCommandType<T>(this IDapperContext context, string connectionStringName,
        string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultWithConnectionUsingDynamicParameters<T>(connectionStringName, commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<T?> QueryFirstOrDefaultWithConnectionAndCommandTypeAsync<T>(this IDapperContext context,
        string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultWithConnectionUsingDynamicParametersAsync<T>(connectionStringName, commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static T? QuerySingleWithConnectionAndCommandType<T>(this IDapperContext context, string connectionStringName,
        string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue= ((DapperContext)context).QuerySingleWithConnectionAndDynamicParameters<T?>(connectionStringName, commandText, parameters, commandType: commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<T?> QuerySingleWithConnectionAndCommandTypeAsync<T>(this IDapperContext context,
        string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryFirstOrDefaultWithConnectionAsync<T>(connectionStringName, commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static IEnumerable<T>? QueryWithConnectionAndCommandType<T>(this IDapperContext context, string connectionStringName,
        string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryWithConnectionUsingDynamicParameters<T>(connectionStringName, commandText, parameters, commandType:commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<IEnumerable<T>?> QueryWithConnectionAndCommandTypeAsync<T>(this IDapperContext context,
        string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandType, commandText ?? string.Empty, values);
        var returnValue = ((DapperContext)context).QueryWithConnectionUsingDynamicParametersAsync<T>(connectionStringName, commandText, parameters, commandType);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }
}