using System;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class ContextCreatorTests
{
    [Fact]
    public void UseContextCreatoreOnceTest()
    {
        DapperContext.ContextCreator = null;
        var contextCreator = MockedSqlDapperContext.UseOnce();
        var dapperContext = DapperContext.CreateInstance();
        var dateTime = dapperContext.GetScalar<DateTime>("select getdate()");
        dapperContext.Dispose();
        Assert.True(null != contextCreator.CreateContext);
    }
}