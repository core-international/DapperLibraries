using System;

namespace DapperLibrary.Interfaces;

public interface ICacheUtility
{
    TValue GetValueFromCache<TValue>(string key, Func<TValue> getValue);
    bool RemoveValueFromCache(string key);
    void Clear();
}