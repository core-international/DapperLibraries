using System;
using System.Data;
#if NET35
using System.Linq;
#endif
using System.Threading.Tasks;
using Dapper;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public T? QueryFirstOrDefault<T>(string connectionStringName, string commandText, CommandType commandType,
        object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue =
            dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefault<T>(
                dapperContext.ConnectionStrings.Current.ConnectionString, commandText, commandType, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

    public async Task<T?> QueryFirstOrDefaultAsync<T>(string connectionStringName, string commandText,
        CommandType commandType, object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parameterNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);
        var returnValue = await
            dapperContext.WithDynamicParametersAndConnection.QueryFirstOrDefaultAsync<T>(
                dapperContext.ConnectionStrings.Current.ConnectionString, commandText, commandType, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parameterNames);
        return returnValue;
    }

}
