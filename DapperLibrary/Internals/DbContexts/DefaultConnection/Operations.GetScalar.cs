using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public Task<int> SaveDataTableAsync(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        bool addDateSuffix = false)
    {
        return dapperContext.ConnectionOperations.SaveDataTableAsync(dapperContext.ConnectionStringToRead, table, rowPreProcessor,
            primaryKeySize, emptyTable, addDateSuffix);
    }

    public virtual T? GetScalar<T>(string? commandText, params object?[] values)
    {
        return dapperContext.ConnectionOperations.GetScalar<T>(dapperContext.ConnectionStringToRead, commandText, CommandType.Text, values);
    }

    public virtual Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values)
    {
        return GetScalarAsync<T>(commandText, CommandType.Text, values);
    }

    public virtual T? GetScalar<T>(string? commandText, CommandType commandType, params object?[] values)
    {
        return dapperContext.ConnectionOperations.GetScalar<T>(dapperContext.ConnectionStringToRead, commandText, commandType, values);
    }

    public virtual async Task<T?> GetScalarAsync<T>(string? commandText, CommandType commandType, 
        params object?[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        if (dapperContext.CommandTimeout != null)
        {
            dbCommand.CommandTimeout = dapperContext.CommandTimeout.Value;
        }
        dbCommand.CommandType=commandType;
        dbCommand.Transaction = dapperContext.Transaction;
        await dbConnection.OpenConnectionAsync(dapperContext.Runner);
        dbCommand.PrepareCommandParameters(dapperContext.DatabaseModel, dapperContext.ParameterModel, commandText, values);
        T? executeScalarAsync;
        try
        {
            if (dapperContext.DatabaseModel.DumpCommand)
            {
                dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }

            if (dapperContext.PauseExecution)
            {
                executeScalarAsync = default;
            }
            else
            {
                executeScalarAsync = await dbCommand.ExecuteScalarAsync<T>(dapperContext.Runner);
                if (values != null)
                {
                    dapperContext.SetOutputParameterValues(values!, dbCommand);
                }
            }
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
        }

        if (((DapperContext)dapperContext).Behavior.CommandBehavior != CommandBehavior.CloseConnection && !((DapperContext)dapperContext).Behavior.KeepOpen)
        {
            dbCommand.Connection.CloseConnection();
        }

        return executeScalarAsync;
    }
}