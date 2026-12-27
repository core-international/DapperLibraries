using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DynamicParameters = Dapper.DynamicParameters;
using SqlMapper = Dapper.SqlMapper;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public SqlMapper.GridReader? QueryMultiple(string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);

        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            dapperContext.ConnectionOperations.QueryMultipleAsync(dapperContext.ConnectionStringToRead, commandText, parameters));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        var returnValue = runAsync.Result;
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

    public Task<SqlMapper.GridReader> QueryMultipleAsync(string? commandText, params object[] values)
    {
        (commandText, var parameters, var outputParameterNames, var parametersNames) =
            dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, commandText ?? string.Empty, values);

        var returnValue = dapperContext.ConnectionOperations.QueryMultipleAsync(dapperContext.ConnectionStringToRead, commandText, parameters);
        dapperContext.SetOutputParameterValues(values, parameters, outputParameterNames, parametersNames);
        return returnValue;
    }

}
