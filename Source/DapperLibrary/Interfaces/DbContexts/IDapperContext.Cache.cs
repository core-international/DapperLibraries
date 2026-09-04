namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    void CleanCacheForTable(string? tableName);
}
