using DapperLibrary.Cache;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public void CleanCacheForTable(string? tableName)
    {
        if (!string.IsNullOrEmpty(tableName))
        {
            CacheUtility.Instance.RemoveValueFromCacheContaining(tableName,
                this.ConnectionStrings.Current.ConnectionString);
        }
    }
}
