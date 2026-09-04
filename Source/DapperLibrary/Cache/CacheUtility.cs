namespace DapperLibrary.Cache;

public static class CacheUtility
{
    public static ICaching Instance { get; } = new Caching();
    public static int DefaultCacheTimeInMinutes { get; set; } = 10;
}