using DapperLibrary.DbContexts;
using DapperLibrary.InMemory.DbContexts;
using Xunit;

namespace DapperLibrary.InMemory.Test;

public class InMemoryTests
{

    [Fact]
    public void TestGetScalar()
    {
        using var context = new InMemoryDapperContext();
        var scalar = context.GetScalar<long>("select {0}", 1);
        Assert.Equal(1, scalar);
    }

    [Fact]
    public void TestGetScalarWithUse()
    {
        InMemoryDapperContext.Use();
        using var context = DapperContext.CreateInstance();
        var scalar = context.GetScalar<long>("select {0}", 1);
        Assert.Equal(1, scalar);
    }
}