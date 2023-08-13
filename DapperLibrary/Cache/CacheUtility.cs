namespace DapperLibrary.Cache;

public static class CacheUtility
{
    public static ICacheUtility Instance { get; } = new CacheHelper();
    public static int DefaultCacheTimeInMinutes { get; set; } = 10;
}