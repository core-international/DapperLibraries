using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public T? QueryFirstOrDefaultAndCommandType<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefault<T>(connectionStringName, commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<T?> QueryFirstOrDefaultAndCommandTypeAsync<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefaultAsync<T>(connectionStringName, commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public T? QuerySingleAndCommandType<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QuerySingle<T?>(connectionStringName, commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<T?> QuerySingleAndCommandTypeAsync<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefaultAsync<T>(connectionStringName, commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public IEnumerable<T>? QueryAndCommandType<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.Query<T>(connectionStringName, commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<IEnumerable<T>?> QueryAndCommandTypeAsync<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QueryAsync<T>(connectionStringName, commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }
}
