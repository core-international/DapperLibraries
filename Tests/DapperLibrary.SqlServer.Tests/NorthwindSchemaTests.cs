using System;
using DapperLibrary.SqlServer.Tests.Helpers;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class NorthwindSchemaTests
{
    [Fact]
    public void OrdersTableSchema_IsCorrect()
    {
        using var dapperContext = NorthwindHelper.CreateNorthwindInMemory();

        // Column names
#pragma warning disable CS8602 // Dereference of a possibly null reference.
        var columnNames = dapperContext.Schema.ColumnNames["Orders"];
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        Assert.Contains("OrderID", columnNames);
        Assert.Contains("OrderDate", columnNames);
        Assert.Contains("ShipName", columnNames);

        // Identity column index (OrderID is first column)
        var identityIndex = dapperContext.Schema.IdentityColumnIndex["Orders"];
        Assert.Equal(0, identityIndex);

        // Primary key contains OrderID
        var pk = dapperContext.Schema.PrimaryKeyColumnNames["Orders"];
        Assert.Contains("OrderID", pk);

        // OrderID is not nullable
        var allowOrderIdNull = dapperContext.Schema.AllowDbNull["Orders", "OrderID"];
        Assert.False(allowOrderIdNull);

        // OrderDate type
        var orderDateType = dapperContext.Schema.ColumnType["Orders", "OrderDate"];
        Assert.Equal(typeof(DateTime), orderDateType);

        // ShipName size
        var shipNameSize = dapperContext.Schema.ColumnSize["Orders", "ShipName"];
        Assert.Equal(40, shipNameSize);
    }
}
