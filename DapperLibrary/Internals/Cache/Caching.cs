using System;
using System.Linq;
using System.Runtime.Caching;

namespace DapperLibrary.Cache;

internal class Caching : ICaching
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

        var item = cache.GetCacheItem(key);

        if (item != null)
        {
            cache.Remove(key);
            return true;
        }

        return false;
    }

    public bool RemoveValueFromCacheContaining(params string[] keys)
    {
        ObjectCache cache = Default;
        var returnValue = false;
        var allKeys = cache.Select(kvp => kvp.Key).ToList();
        foreach (var currentKey in allKeys)
        {
            if (keys.All(k => !string.IsNullOrEmpty(k) && currentKey.Contains(k)))
            {
                returnValue |= RemoveValueFromCache(currentKey);
            }
        }
        return returnValue;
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