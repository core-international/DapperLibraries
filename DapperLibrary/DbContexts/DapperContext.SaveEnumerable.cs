using System.Collections.Generic;
using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.SaveEnumerable(values, tableName, logger);
    }

    public int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null,
        ILogger? logger = null)
    {
        return LowLevel.SaveEnumerableUsingCommandText(values, commandText, parameters, tableName, logger);
    }

    public Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.SaveEnumerableAsync(values, tableName, logger);
    }

    public Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText, object? parameters,
        string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.SaveEnumerableUsingCommandTextAsync(values, commandText, parameters, tableName, logger);
    }

    public int SaveEnumerableWithConnection<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null)
    {
        return LowLevel.SaveEnumerableWithConnection(connectionStringName, values, tableName, logger);
    }

    public int SaveEnumerableUsingCommandTextWithConnection<T>(string connectionStringName, IEnumerable<T> values, string commandText,
        object? parameters, string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.SaveEnumerableUsingCommandTextWithConnection(connectionStringName, values, commandText, parameters, tableName, logger);
    }

    public Task<int> SaveEnumerableWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.SaveEnumerableWithConnectionAsync(connectionStringName, values, tableName, logger);
    }

    public Task<int> SaveEnumerableUsingCommandTextWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string commandText, object? parameters, string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.SaveEnumerableUsingCommandTextWithConnectionAsync(connectionStringName, values, commandText,
            parameters, tableName, logger);
    }

}