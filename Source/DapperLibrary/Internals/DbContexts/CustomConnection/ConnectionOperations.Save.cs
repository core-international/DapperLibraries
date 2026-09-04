using System;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public int Save<T>(string connectionStringName, T value, string? tableName = null)
    {
        var returnValue = dapperContext.EnumerableContext.GetEnumerableReturnValue<T>("SaveEnumerable",
            connectionStringName, value, tableName);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return dapperContext.LowLevel.Save(connectionStringName, value, tableName, null).N;
    }

    public async Task<int> SaveAsync<T>(string connectionStringName, T value, string? tableName = null)
    {
        var returnValue = await dapperContext.EnumerableContext.GetEnumerableReturnValueAsync<T>(
            "SaveEnumerableAsync", connectionStringName, value, tableName);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await dapperContext.LowLevel.SaveAsync(connectionStringName, value, tableName, null)).N;
    }
}
