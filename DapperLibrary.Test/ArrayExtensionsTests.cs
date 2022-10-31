using DapperLibrary.Extensions.BaseTypes;
using Xunit;

namespace DapperLibrary.Test
{
    public class ArrayExtensionsTests
    {
        [Fact]
        public void TestSplit()
        {
            var strings = new string[] { "a", "b", "c", "d", "e" };
            var split = strings.Split(2);
            Assert.Equal(3, split.Length);
        }
    }
}