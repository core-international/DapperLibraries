using DapperLibrary.DbContexts;
using System.Data;
using System.Threading.Tasks;
using DynamicParameters = Dapper.DynamicParameters;
using SqlMapper = Dapper.SqlMapper;

namespace DapperLibrary.Data.Context;

public static class DynamicParametersQueryMultipleExtensions
{
    public static SqlMapper.GridReader QueryMultiple(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters,var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);

        var runAsync = context.Runner.ExecuteAsync(() =>
            QueryMultipleWithConnectionAsync(context, context.ConnectionStringToRead, commandText, parameters));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        var returnValue = runAsync.Result;
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static SqlMapper.GridReader QueryMultipleWithConnection(this IDapperContext context, string connectionStringName,
        string? commandText, params object[] values)
    {
        (commandText, var parameters,var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);

        var runAsync = context.Runner.ExecuteAsync(() =>
            QueryMultipleWithConnectionAsync(context, connectionStringName, commandText, parameters));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        var returnValue = runAsync.Result;
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<SqlMapper.GridReader> QueryMultipleAsync(this IDapperContext context, string? commandText, params object[] values)
    {
        (commandText, var parameters,var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);

        var returnValue = QueryMultipleWithConnectionAsync(context, context.ConnectionStringToRead, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public static Task<SqlMapper.GridReader> QueryMultipleWithConnectionAsync(this IDapperContext context, string connectionStringName,
        string? commandText, params object[] values)
    {
        (commandText, var parameters,var outputParameterNames, var parametersNames) = context.ParameterModel.PrepareDynamicParameters(context, commandText ?? string.Empty, values);

        var returnValue = DoQueryMultipleWithConnectiondynamicParametersAsync(context, connectionStringName, commandText, parameters);
        context.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    private static Task<SqlMapper.GridReader> DoQueryMultipleWithConnectiondynamicParametersAsync(this IDapperContext context,
        string connectionStringName, string? commandText, DynamicParameters? dynamicParameters)
    {
        return context.Runner.ExecuteAsync(() =>
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            var commandType = context.CleanCommandType(CommandType.Text, ref commandText);
            return SqlMapper.QueryMultiple(dbConnection, commandText, dynamicParameters, 
                null, null, commandType);
        });
    }
}
