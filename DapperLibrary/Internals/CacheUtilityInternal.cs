using System;
using System.Runtime.Caching;
using DapperLibrary.Cache;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Internals;

internal class CacheUtilityInternal : ICacheUtility
{
    public TValue GetValueFromCache<TValue>(string key, Func<TValue> getValue)
    {
        ObjectCache cache = Default;

        CacheItem? item = cache.GetCacheItem(key);

        if (item == null)
        {
            CacheItemPolicy policy = new CacheItemPolicy
            {
                SlidingExpiration = TimeSpan.FromMinutes(CacheUtility.DefaultCacheTimeInMinutes)
            };

            var value = getValue.Invoke();
            item = new CacheItem(key, value);

            cache.Set(item, policy);
            return value;
        }

        return (TValue)item.Value;
    }

    private MemoryCache Default { get; set; } = new(nameof(CacheUtility));

    public bool RemoveValueFromCache(string key)
    {
        ObjectCache cache = Default;

        CacheItem? item = cache.GetCacheItem(key);

        if (item != null)
        {
            cache.Remove(key);
            return true;
        }

        return false;
    }

    public void Clear()
    {
        lock (this)
        {
            Default.Dispose();
            Default = new MemoryCache(nameof(CacheUtility));
        }
    }
}