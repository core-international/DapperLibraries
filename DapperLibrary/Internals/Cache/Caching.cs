using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;

namespace DapperLibrary.Cache;

internal class Caching : ICaching
{
    // Guards both the Default reference and the compound read-then-write sequences below. The
    // previous code locked on "this" in Clear() only, while the readers took no lock at all and
    // Default could be swapped out from under an in-flight read.
    private readonly object _lockObject = new();

    private MemoryCache _default = new(nameof(CacheUtility));

    public MemoryCache Default
    {
        get
        {
            lock (_lockObject)
            {
                return _default;
            }
        }
        set
        {
            lock (_lockObject)
            {
                _default = value;
            }
        }
    }

    public TValue? GetValueFromCache<TValue>(string key, Func<TValue> getValue)
    {
        // GetCacheItem is a single atomic lookup; the previous Contains-then-GetCacheItem pair left
        // a window in which the entry could expire between the two calls, returning a null item
        // that was then treated as "not cached" and silently re-queried.
        var cache = Default;
        var item = cache.GetCacheItem(key);
        if (item?.Value is TValue cached)
        {
            return cached;
        }

        var value = getValue.Invoke();
        if (value == null)
        {
            return default;
        }

        var policy = new CacheItemPolicy
        {
            SlidingExpiration = TimeSpan.FromMinutes(CacheUtility.DefaultCacheTimeInMinutes)
        };
        cache.Set(new CacheItem(key, value), policy);
        return value;
    }

    public bool RemoveValueFromCache(string key)
    {
        // Remove returns the evicted entry, so no separate existence check is needed - and cannot
        // race with a concurrent eviction.
        return Default.Remove(key) != null;
    }

    public bool RemoveValueFromCacheContaining(params string[] keys)
    {
        var cache = Default;
        var returnValue = false;
        var allKeys = cache.Select(kvp => kvp.Key).ToList();
        foreach (var currentKey in allKeys)
        {
            if (keys.All(k => !string.IsNullOrEmpty(k) && currentKey.Contains(k)))
            {
                returnValue |= cache.Remove(currentKey) != null;
            }
        }

        return returnValue;
    }

    public void Clear()
    {
        MemoryCache previous;
        lock (_lockObject)
        {
            previous = _default;
            _default = new MemoryCache(nameof(CacheUtility));
        }

        // Disposed outside the lock, and after the replacement is already visible, so a concurrent
        // reader can never observe a disposed cache.
        previous.Dispose();
    }
}
