using DapperLibrary.Cache;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class CacheExtension
{
    public static void CleanCacheForTable(this DapperContext dapperContext, string? tableName)
    {
        if (!string.IsNullOrEmpty(tableName))
        {
            CacheUtility.Instance.RemoveValueFromCacheContaining(tableName!, dapperContext.ConnectionString.Current.ConnectionString);
        }
    }

}