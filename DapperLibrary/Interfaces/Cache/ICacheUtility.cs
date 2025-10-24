using System;

namespace DapperLibrary.Cache;

public interface ICacheUtility
{
    TValue? GetValueFromCache<TValue>(string key, Func<TValue> getValue);
    bool RemoveValueFromCache(string key);
    bool RemoveValueFromCacheContaining(params string[] keys);
    void Clear();
}