using System.Runtime.Caching;

namespace DapperLibrary.Tests.Helpers;

public class TestMemoryCache : MemoryCache
{
    public TestMemoryCache() : base("name")
    {
    }
}