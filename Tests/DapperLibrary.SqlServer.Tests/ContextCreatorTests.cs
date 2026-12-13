using System;
using DapperLibrary.Factory;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class ContextCreatorTests
{
    [Fact]
    public void UseContextCreatoreOnceTest()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = null;
        var contextCreator = MockedSqlDapperContext.UseOnce();
        var dapperContext = DapperContextFactory.Instance.CreateDapperContext();
        var dateTime = dapperContext?.Operations.GetScalar<DateTime>("select getdate()");
        dapperContext?.Dispose();
        Assert.True(null != contextCreator.CreateContext);
    }
}