using System.Collections.Generic;
using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.DeleteEnumerable(values, tableName, logger);
    }

    public Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.DeleteEnumerableAsync(values, tableName, logger);
    }

    public int DeleteEnumerableWithConnection<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null)
    {
        return LowLevel.DeleteEnumerableWithConnection(connectionStringName, values, tableName, logger);
    }

    public Task<int> DeleteEnumerableWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null, ILogger? logger = null)
    {
        return LowLevel.DeleteEnumerableWithConnectionAsync(connectionStringName, values, tableName, logger);
    }

}