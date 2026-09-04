using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public IEnumerable<T>? Query<T>(string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParameters.Query<T>(commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParameters.QueryAsync<T>(commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public T? QueryFirstOrDefault<T>(string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParameters.QueryFirstOrDefault<T>(commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParameters.QueryFirstOrDefaultAsync<T>(commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public T? QuerySingle<T>(string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParameters.QuerySingle<T?>(commandText, parameters, commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<T?> QuerySingleAsync<T>(string? commandText, CommandType commandType, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandType, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParameters.QuerySingleAsync<T?>(commandText, dynamicParameters: parameters, commandType: commandType);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

}
