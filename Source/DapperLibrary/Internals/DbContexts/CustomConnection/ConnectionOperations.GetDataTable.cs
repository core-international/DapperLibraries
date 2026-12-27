using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public virtual DataTable? GetDataTable(string connectionStringName, string? commandText,
        ILogger? logger, params object?[] values)
    {
        return GetDataTable(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual Task<DataTable?> GetDataTableAsync(string connectionStringName,
        string? commandText, params object?[] values)
    {
        return GetDataTableAsync(connectionStringName, commandText, CommandType.Text, values);
    }

    public virtual DataTable? GetDataTable(string connectionStringName, string? commandText,
        CommandType commandType, params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            GetDataTableAsync(connectionStringName, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<DataTable?> GetDataTableAsync(string connectionStringName,
        string? commandText, CommandType commandType, params object?[] values)
    {
        var dataReader =
            await GetDataReaderAsync(connectionStringName, dapperContext.Behavior.CommandBehavior, commandText, commandType, values);
        try
        {
            var dataTable = dataReader?.ToDataTable();
            return dataTable;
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