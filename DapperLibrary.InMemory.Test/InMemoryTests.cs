using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.InMemory.DbContexts;

namespace DapperLibrary.InMemory.Test;

public class InMemoryTests
{

    [Test]
    public void TestGetScalar()
    {
        using var context = new InMemoryDapperContext();
        var scalar = context.GetScalar<long>("select {0}", 1);
        Assert.AreEqual(1, scalar);
    }
}