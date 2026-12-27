using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public virtual DataSet? GetDataSet(string connectionStringName, string? commandText,
        ILogger? logger, params object?[] values)
    {
        return GetDataSet(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual Task<DataSet?> GetDataSetAsync(string connectionStringName,
        string? commandText, params object?[] values)
    {
        return GetDataSetAsync(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual DataSet? GetDataSet(string connectionStringName, string? commandText,
        CommandType commandType, params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            GetDataSetAsync(connectionStringName, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<DataSet?> GetDataSetAsync(string connectionStringName,
        string? commandText, CommandType commandType, params object?[] values)
    {
        var dataReader =
            await GetDataReaderAsync(connectionStringName, dapperContext.Behavior.CommandBehavior, commandText, commandType, values);
        try
        {
            var dataSet = dataReader?.ToDataSet();
            return dataSet;
        }
        catch (Exception e)
        {
            dapperContext.DatabaseModel.Logger?.LogError(e, e.Message);

            var thisException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw thisException;
            }

            dapperContext.Exception = thisException;

            return null;
        }
        finally
        {
            dataReader?.Dispose();
        }
    }
}