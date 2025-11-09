using System;

namespace DapperLibrary.Cache;

public interface ICaching
{
    TValue? GetValueFromCache<TValue>(string key, Func<TValue> getValue);
    bool RemoveValueFromCache(string key);
    bool RemoveValueFromCacheContaining(params string[] keys);
    void Clear();
}