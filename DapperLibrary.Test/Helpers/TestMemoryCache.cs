using System.Runtime.Caching;

namespace DapperLibrary.Test.Helpers;

public class TestMemoryCache : MemoryCache
{
    public TestMemoryCache() : base("name")
    {
    }
}