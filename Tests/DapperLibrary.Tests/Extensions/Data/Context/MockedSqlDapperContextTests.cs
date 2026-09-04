using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class MockedSqlDapperContextTests
{
    [Fact]
    public void MockedSqlDapperContext_CanReuseDb()
    {
        // Arrange
        var useMaster = MockedSqlDapperContext.UseMaster;
        var reuseDb = MockedSqlDapperContext.ReuseDb;
        MockedSqlDapperContext.UseMaster = false;
        MockedSqlDapperContext.ReuseDb = true;

        // Act
        var dapperContext = MockedSqlDapperContext.GetInstance();
        var dbPathName = ((DapperContext?)dapperContext)?.DbPathName;
        var dataTable = TestDataTableHelper.GetDataTable();
        dapperContext.CreateDataTableIfNotExists(dataTable);
        dapperContext.DropTableIfExists(dataTable);
        dapperContext.Dispose();
        var exists = File.Exists(dbPathName);
        var otherDapperContext = MockedSqlDapperContext.GetInstance();
        var otherDbPathName = ((DapperContext?)otherDapperContext)?.DbPathName;
        dataTable = TestDataTableHelper.GetDataTable();
        otherDapperContext.CreateDataTableIfNotExists(dataTable);
        otherDapperContext.DropTableIfExists(dataTable);
        otherDapperContext.Dispose();
        var otherExists = File.Exists(dbPathName);
        MockedSqlDapperContext.ReuseDb = false;
        var notExists = File.Exists(dbPathName);
        otherDapperContext = MockedSqlDapperContext.GetInstance();
        dataTable = TestDataTableHelper.GetDataTable();
        otherDapperContext.CreateDataTableIfNotExists(dataTable);
        var pathName = ((DapperContext?)otherDapperContext)?.DbPathName;
        otherDapperContext.DropTableIfExists(dataTable);
        otherDapperContext.Dispose();
        var otherNotExists = File.Exists(pathName);
        MockedSqlDapperContext.ReuseDb = reuseDb;
        MockedSqlDapperContext.UseMaster = useMaster;

        // Assert
        Assert.Equal(dbPathName, otherDbPathName);
        Assert.NotEqual(dbPathName, pathName);
        Assert.True(exists);
        Assert.True(otherExists);
        Assert.False(notExists);
        Assert.False(otherNotExists);
    }

}