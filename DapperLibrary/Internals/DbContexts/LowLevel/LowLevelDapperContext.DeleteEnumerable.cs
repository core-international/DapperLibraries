using System.Collections.Generic;
using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{
    public int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = Delete(value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

    public async Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null, ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = await DeleteAsync(value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

    public int DeleteEnumerableWithConnection<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                DeleteWithConnection(connectionStringName, value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

    public async Task<int> DeleteEnumerableWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null, ILogger? logger = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                await DeleteWithConnectionAsync(connectionStringName, value, tableName, logger, commandText);
            n += r;
        }

        return n;
    }

}