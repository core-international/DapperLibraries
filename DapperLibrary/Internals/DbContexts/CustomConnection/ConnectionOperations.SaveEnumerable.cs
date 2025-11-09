using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public int SaveEnumerable<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerable(connectionStringName, values, tableName);
    }

    public Task<int> SaveEnumerableAsync<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerableAsync(connectionStringName, values, tableName);
    }
    public int SaveEnumerableUsingCommandText<T>(string connectionStringName, IEnumerable<T> values, string commandText, object? parameters, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerableUsingCommandText(connectionStringName, values, commandText, parameters, tableName);
    }

    public Task<int> SaveEnumerableUsingCommandTextAsync<T>(string connectionStringName, IEnumerable<T> values, string commandText, object? parameters, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerableUsingCommandTextAsync(connectionStringName, values, commandText, parameters, tableName);
    }
}
