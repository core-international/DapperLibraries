using System;
using DapperLibrary.DbContexts;
using DapperLibrary.SqlServer.Tests.Helpers;
using DapperLibrary.SqlServer.Tests.Models;
using Xunit;
using Xunit.Abstractions;

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class NorthwindTests(ITestOutputHelper output)
{
    [Fact]
    public void TestWithNorthwind()
    {
        using var dapperContext = NorthwindHelper.CreateNorthwindInMemory();
        var sql = "select * from Orders where OrderId = @OrderId";
        var product = ((DapperContext)dapperContext).WithDynamicParameters.QuerySingle<Order>(sql, new { OrderId = 10248 });
        output.WriteLine($"{product!.OrderId} {product.OrderDate}");
    }

    [Fact]
    public void TestWithNorthwindWithDynamicParameters()
    {
        using var dapperContext = NorthwindHelper.CreateNorthwindInMemory();
        var sql = "select * from Orders where OrderId = {0} and OrderDate<{1}";
        (sql, var parameters, _, _) = ((DapperContext)dapperContext).ParameterModel.PrepareDynamicParameters(dapperContext, sql, 10248, DateTime.Today);
        var product = ((DapperContext)dapperContext).WithDynamicParameters.QuerySingle<Order>(sql, parameters);
        output.WriteLine($"{product!.OrderId} {product.OrderDate}");
    }

    [Fact]
    public void TestWithNorthwindGetDataReader()
    {
        var dapperContext = NorthwindHelper.CreateNorthwindInMemory();
        var sql = "select * from Orders where OrderId = {0} and OrderDate<{1}";
        var product = dapperContext.Operations.GetDataReader(sql, 10248, DateTime.Today);
        product!.Read();
        var orderId = product["OrderId"].ToInt32();
        dapperContext.Dispose();

        Assert.True(10248 == orderId);
    }
}