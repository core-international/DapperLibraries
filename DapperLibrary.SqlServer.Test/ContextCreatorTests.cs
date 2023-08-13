using System;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using NUnit.Framework;

namespace DapperLibrary.SqlServer.Test;

public class ContextCreatorTests
{
    [Test]
    public void UseContextCreatoreOnceTest()
    {
        DapperContext.ContextCreator = null;
        var contextCreator = MockedSqlDapperContext.UseOnce();
        var dapperContext = DapperContext.CreateInstance();
        var dateTime = dapperContext.GetScalar<DateTime>("select getdate()");
        dapperContext.Dispose();
        Assert.IsNotNull(contextCreator.CreateContext);
    }
}