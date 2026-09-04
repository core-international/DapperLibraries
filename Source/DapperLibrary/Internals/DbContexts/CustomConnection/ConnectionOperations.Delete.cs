using System;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public int Delete<T>(string connectionStringName, T value, string? tableName = null)
    {
        var returnValue = dapperContext.EnumerableContext.GetEnumerableReturnValue<T>("DeleteEnumerable", connectionStringName, value,
            tableName);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return dapperContext.LowLevel.Delete(connectionStringName, value,
            tableName, null).N;
    }

    public async Task<int> DeleteAsync<T>(string connectionStringName, T value,
        string? tableName = null)
    {
        var returnValue = await dapperContext.EnumerableContext.
            GetEnumerableReturnValueAsync<T>("DeleteEnumerableAsync",
            connectionStringName, value, tableName);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await dapperContext.LowLevel.DeleteAsync(connectionStringName,
            value, tableName, null)).N;
    }
}
