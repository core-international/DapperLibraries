using DapperLibrary.Cache;
using Xunit;

namespace DapperLibrary.Test
{
    public class CacheUtilityTests
    {
        [Fact]
        public void TestCacheUtility()
        {
            int i = 0;
            var valueFromCache = CacheUtility.Instance.GetValueFromCache("TablesI", () => ++i);
            var otherValueFromCache = CacheUtility.Instance.GetValueFromCache("TablesI", () => ++i);
            CacheUtility.Instance.Clear();
            var fromCache = CacheUtility.Instance.GetValueFromCache("TablesI", () => ++i);
            Assert.Equal(1,valueFromCache);
            Assert.Equal(1, otherValueFromCache);
            Assert.Equal(2, fromCache);
        }
    }
}
