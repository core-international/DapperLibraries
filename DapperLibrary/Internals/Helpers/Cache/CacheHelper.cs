using System;
using System.Runtime.Caching;

namespace DapperLibrary.Cache;

internal class CacheHelper : ICacheUtility
{
    public TValue? GetValueFromCache<TValue>(string key, Func<TValue> getValue)
    {
        ObjectCache cache = Default;

        CacheItem? item = null;
        if (cache.Contains(key))
        {
            var cacheItem = (object)cache.GetCacheItem(key);
            item = (CacheItem?)cacheItem;
        }

        if (item == null)
        {
            var policy = new CacheItemPolicy
            {
                SlidingExpiration = TimeSpan.FromMinutes(CacheUtility.DefaultCacheTimeInMinutes)
            };
            var value = getValue.Invoke();
            if (value != null)
            {
                item = new CacheItem(key, value);

                cache.Set(item, policy);
                return value;
            }

        }

        object? itemValue = null;
        if (item != null)
        {
            itemValue = item.Value;
        }

        if (itemValue == null)
        {
            return default;
        }
        return (TValue?)itemValue;
    }

    public MemoryCache Default { get; set; } = new(nameof(CacheUtility));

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