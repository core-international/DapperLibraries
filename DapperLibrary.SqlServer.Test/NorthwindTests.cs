using System;
using DapperLibrary.SqlServer.Test.Helpers;
using DapperLibrary.SqlServer.Test.Models;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class NorthwindTests
{
    [Fact]
    public void TestWithNorthwind()
    {
        var dapperContext = NorthwindHelper.CreateNorthwindInMemory();
        var sql = "select * from Orders where OrderId = @OrderId";
        var product = dapperContext.QuerySingleWithDynamicParameters<Order>(sql, new { OrderId = 10248 });
        Console.WriteLine($"{product.OrderId} {product.OrderDate}");

        dapperContext.Dispose();
    }

    [Fact]
    public void TestWithNorthwindWithDynamicParameters()
    {
        using var dapperContext = NorthwindHelper.CreateNorthwindInMemory();
        var sql = "select * from Orders where OrderId = {0} and OrderDate<{1}";
        (sql, var parameters, _, _)=dapperContext.ParameterModel.PrepareDynamicParameters(dapperContext, sql, 10248, DateTime.Today);
        var product = dapperContext.QuerySingleWithDynamicParameters<Order>(sql, parameters);
        Console.WriteLine($"{product.OrderId} {product.OrderDate}");

        dapperContext.Dispose();
    }

    [Fact]
    public void TestWithNorthwindGetDataReader()
    {
        var dapperContext = NorthwindHelper.CreateNorthwindInMemory();
        var sql = "select * from Orders where OrderId = {0} and OrderDate<{1}";
        var product = dapperContext.GetDataReader(sql, 10248, DateTime.Today);
        product.Read();
        var orderId = product["OrderId"].ToInt32();
        dapperContext.Dispose();

        Assert.True(10248 == orderId);
    }
}