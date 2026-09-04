using System;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public int Delete<T>(T value, string? tableName = null)
    {
        var returnValue = dapperContext.EnumerableContext.GetEnumerableReturnValue<T>(
            "DeleteEnumerable", value, tableName);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return dapperContext.LowLevel.Delete(value, tableName, null).N;
    }

    public async Task<int> DeleteAsync<T>(T value, string? tableName = null)
    {
        var returnValue = await dapperContext.EnumerableContext.
            GetEnumerableReturnValueAsync<T>("DeleteEnumerableAsync", value, tableName);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await dapperContext.LowLevel.DeleteAsync(value, tableName, null)).N;
    }

}
