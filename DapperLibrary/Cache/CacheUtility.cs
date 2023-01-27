using DapperLibrary.Interfaces;
using DapperLibrary.Internals;

namespace DapperLibrary.Cache;

public static class CacheUtility
{
    public static ICacheUtility Instance { get; } = new CacheUtilityInternal();
    public static int DefaultCacheTimeInMinutes { get; set; }= 10;
}