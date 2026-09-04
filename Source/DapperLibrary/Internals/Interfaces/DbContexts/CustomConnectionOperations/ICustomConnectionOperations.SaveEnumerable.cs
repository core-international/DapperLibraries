using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    int SaveEnumerableUsingCommandText<T>(string connectionStringName, IEnumerable<T> values, string commandText, object? parameters, string? tableName = null);
    Task<int> SaveEnumerableUsingCommandTextAsync<T>(string connectionStringName, IEnumerable<T> values, string commandText, object? parameters, string? tableName = null);
    int SaveEnumerable<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null);
    Task<int> SaveEnumerableAsync<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null);
}
