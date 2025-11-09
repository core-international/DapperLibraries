using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public T? QueryFirstOrDefault<T>(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefault<T>(connectionStringName, commandText, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefaultAsync<T>(connectionStringName, commandText, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public T? QuerySingle<T>(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QuerySingle<T?>(connectionStringName, commandText, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public Task<T> QuerySingleAsync<T>(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QuerySingleAsync<T>(connectionStringName, commandText, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public IEnumerable<T>? Query<T>(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.Query<T>(connectionStringName, commandText, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public Task<IEnumerable<T>?> QueryAsync<T>(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue = dapperContext.WithDynamicParametersAndConnection.QueryAsync<T>(connectionStringName, commandText, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }
}
