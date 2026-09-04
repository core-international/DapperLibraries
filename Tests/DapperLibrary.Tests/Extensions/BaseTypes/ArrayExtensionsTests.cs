using Xunit;

namespace DapperLibrary.Tests.Extensions.BaseTypes;

public class ArrayExtensionsTests
{
    [Fact]
    public void TestSplit()
    {
        var strings = new[] { "a", "b", "c", "d", "e" };
        var split = strings.Split(2);
        Assert.Equal(3, split.Length);
    }
}