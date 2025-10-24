using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public int Save<T>(T value, string? tableName = null, ILogger? logger = null)
    {
        var returnValue = EnumerableContext.GetEnumerableReturnValue<T>("SaveEnumerable", value,
            tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return LowLevel.Save(value, tableName, logger, null).N;
    }

    public async Task<int> SaveAsync<T>(T value, string? tableName = null, ILogger? logger = null)
    {
        var returnValue = await EnumerableContext.GetEnumerableReturnValueAsync<T>(
            "SaveEnumerableAsync", value, tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await LowLevel.SaveAsync(value, tableName, logger, null)).N;
    }

    public int SaveWithConnection<T>(string connectionStringName, T value, string? tableName = null,
        ILogger? logger = null)
    {
        var returnValue = EnumerableContext.GetEnumerableReturnValue<T>("SaveEnumerableWithConnection", 
            connectionStringName, value, tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return LowLevel.SaveWithConnection(connectionStringName, value, tableName, logger, null).N;
    }

    public async Task<int> SaveWithConnectionAsync<T>(string connectionStringName, T value, string? tableName = null,
        ILogger? logger = null)
    {
        var returnValue = await EnumerableContext.GetEnumerableReturnValueAsync<T>("SaveEnumerableWithConnectionAsync", 
            connectionStringName, value, tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await LowLevel.SaveWithConnectionAsync(connectionStringName, value, tableName, logger, null)).N;
    }
}