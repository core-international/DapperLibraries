using System;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public virtual DataTable GetDataTable(string? commandText, params object?[]? values)
    {
        using var dataReader =
            dapperContext.WithConnection.GetDataReader(dapperContext.ConnectionStringToRead, dapperContext.Behavior.CommandBehavior, commandText, CommandType.Text, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public virtual async Task<DataTable?> GetDataTableAsync(string? commandText, params object?[]? values)
    {
        using var dataReader =
            await dapperContext.ConnectionOperations.GetDataReaderAsync(dapperContext.ConnectionStringToRead, dapperContext.Behavior.CommandBehavior,
                commandText, CommandType.Text, values);

        var dataTable = dataReader?.ToDataTable();
        return dataTable;
    }

    public virtual DataTable GetDataTable(string? commandText, CommandType commandType, params object[] values)
    {
        using var dataReader =
            dapperContext.WithConnection.GetDataReader(dapperContext.ConnectionStringToRead, dapperContext.Behavior.CommandBehavior, commandText, commandType, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public virtual async Task<DataTable?> GetDataTableAsync(string? commandText, CommandType commandType,
        params object[] values)
    {
        using var dataReader =
            await dapperContext.ConnectionOperations.GetDataReaderAsync(dapperContext.ConnectionStringToRead, dapperContext.Behavior.CommandBehavior, commandText, commandType, values);

        var dataTable = dataReader?.ToDataTable();
        return dataTable;
    }
}