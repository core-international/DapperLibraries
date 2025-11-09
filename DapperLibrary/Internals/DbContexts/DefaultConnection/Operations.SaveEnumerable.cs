using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerable(values, tableName);
    }

    public Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerableAsync(values, tableName);
    }

    public int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerableUsingCommandText(values, commandText, parameters, tableName);
    }

    public Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null)
    {
        return dapperContext.LowLevel.SaveEnumerableUsingCommandTextAsync(values, commandText, parameters, tableName);
    }

}
