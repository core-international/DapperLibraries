using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public int Delete<T>(T value, string? tableName = null, ILogger? logger = null)
    {
        var returnValue = EnumerableContext.GetEnumerableReturnValue<T>("DeleteEnumerable", value, tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return LowLevel.Delete(value, tableName, logger, null).N;
    }

    public async Task<int> DeleteAsync<T>(T value, string? tableName = null, ILogger? logger = null)
    {
        var returnValue = await EnumerableContext.GetEnumerableReturnValueAsync<T>("DeleteEnumerableAsync", 
            value, tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await LowLevel.DeleteAsync(value, tableName, logger, null)).N;
    }

    public int DeleteWithConnection<T>(string connectionStringName, T value, string? tableName = null,
        ILogger? logger = null)
    {
        var returnValue = EnumerableContext.GetEnumerableReturnValue<T>("DeleteEnumerableWithConnection", connectionStringName, value, 
            tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return LowLevel.DeleteWithConnection(connectionStringName, value, tableName, logger, null).N;
    }

    public async Task<int> DeleteWithConnectionAsync<T>(string connectionStringName, T value, string? tableName = null,
        ILogger? logger = null)
    {
        var returnValue = await EnumerableContext.GetEnumerableReturnValueAsync<T>("DeleteEnumerableWithConnectionAsync", 
            connectionStringName, value, tableName, logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await LowLevel.DeleteWithConnectionAsync(connectionStringName, value, tableName, logger, null)).N;
    }

}