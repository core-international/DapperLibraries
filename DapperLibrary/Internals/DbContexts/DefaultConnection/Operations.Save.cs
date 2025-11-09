using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public int Save<T>(T value, string? tableName = null)
    {
        var returnValue = dapperContext.EnumerableContext.GetEnumerableReturnValue<T>(
            "SaveEnumerable", value, tableName, dapperContext.DatabaseModel.Logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return dapperContext.LowLevel.Save(value, tableName, null).N;
    }

    public async Task<int> SaveAsync<T>(T value, string? tableName = null)
    {
        var returnValue = await dapperContext.EnumerableContext.GetEnumerableReturnValueAsync<T>(
            "SaveEnumerableAsync", value, tableName);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return (await dapperContext.LowLevel.SaveAsync(value, tableName, null)).N;
    }
}
