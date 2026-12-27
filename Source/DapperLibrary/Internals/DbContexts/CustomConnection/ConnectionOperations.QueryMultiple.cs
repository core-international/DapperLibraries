using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DynamicParameters = Dapper.DynamicParameters;
using SqlMapper = Dapper.SqlMapper;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public SqlMapper.GridReader? QueryMultiple(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);

        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            QueryMultipleAsync(connectionStringName, commandText, parameters));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        var returnValue = runAsync.Result;
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<SqlMapper.GridReader> QueryMultipleAsync(string connectionStringName, string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);

        var returnValue = dapperContext.WithDynamicParametersAndConnection.DoQueryMultipleAsync(connectionStringName, commandText, parameters, dapperContext.CommandTimeout);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

}
