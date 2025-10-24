using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.LowLevel;

public partial interface ILowLevelDapperContext
{
    int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null);

    Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null);

    int SaveEnumerableWithConnection<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null, ILogger? logger = null);

    Task<int> SaveEnumerableWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null, ILogger? logger = null);

    int SaveEnumerableUsingCommandTextWithConnection<T>(string connectionStringName, IEnumerable<T> values, string commandText,
        object? parameters, string? tableName = null, ILogger? logger = null);

    int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null,
        ILogger? logger = null);

    Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null,
        ILogger? logger = null);

    Task<int> SaveEnumerableUsingCommandTextWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string commandText, object? parameters, string? tableName = null, ILogger? logger = null);

}