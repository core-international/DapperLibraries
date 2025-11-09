using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null);
    Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null);
    int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null);
    Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null);
}
