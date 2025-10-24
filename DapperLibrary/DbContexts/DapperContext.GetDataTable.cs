using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual DataTable? GetDataTableWithConnection(string connectionStringName, string? commandText,
        ILogger? logger,
        params object[] values)
    {
        return GetDataTableWithConnection(connectionStringName, commandText, CommandType.Text, logger, values);
    }

    public virtual Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName,
        string? commandText, params object[] values)
    {
        return GetDataTableWithConnectionAsync(connectionStringName, commandText, CommandType.Text, null, values);
    }

    public virtual Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName, string? commandText,
        ILogger? logger, params object[] values)
    {
        return GetDataTableWithConnectionAsync(connectionStringName, commandText, CommandType.Text, logger, values);
    }

    public virtual DataTable? GetDataTableWithConnection(string connectionStringName, string? commandText,
        CommandType commandType,
        ILogger? logger, params object[] values)
    {
        var runAsync = Runner.ExecuteAsync(() =>
            GetDataTableWithConnectionAsync(connectionStringName, commandText, commandType, logger, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName,
        string? commandText, CommandType commandType, params object[] values)
    {
        return GetDataTableWithConnectionAsync(connectionStringName, commandText, commandType, null, values);
    }

    public virtual async Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName, string? commandText, CommandType commandType,
        ILogger? logger, params object[] values)
    {
        var dataReader =
            await GetDataReaderWithConnectionAsync(connectionStringName, commandText, commandType, values);
        try
        {
            if (dataReader != null)
            {
                var dataTable = dataReader.ToDataTable();
                return dataTable;
            }

            return null;
        }
        catch (Exception e)
        {
            if (logger != null)
            {
                logger.LogError(e, e.Message);
            }

            var thisException = new DapperContextException(e);
            if (ThrowExceptions)
            {
                throw thisException;
            }

            Exception = thisException;

            return null;
        }
        finally
        {
            dataReader?.Dispose();
        }
    }
}