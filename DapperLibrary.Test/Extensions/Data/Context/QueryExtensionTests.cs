using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class QueryExtensionTests
{
    [Fact]
    public void Query_InvokesQueryWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var commandText = $"SELECT * FROM {dataTable.TableName}";
        dapperContext.CreateDataTableIfNotExists(dataTable);

        // Act
        dapperContext.Query<int>(commandText);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public void QueryWithConnection_InvokesQueryWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var commandText = $"SELECT * FROM {dataTable.TableName}";
        dapperContext.CreateDataTableIfNotExists(dataTable);

        // Act
        dapperContext.QueryWithConnection<int>("connectionStringName", commandText);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task QueryAsync_InvokesQueryWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var commandText = $"SELECT * FROM {dataTable.TableName}";
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);

        // Act
        await dapperContext.QueryAsync<int>(commandText);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task QueryWithConnectionAsync_InvokesDoQueryWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var commandText = $"SELECT * FROM {dataTable.TableName}";
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);

        // Act
        await dapperContext.QueryWithConnectionAsync<int>("connectionStringName", commandText);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task DoQueryWithConnectionAsync_InvokesDapperQuery()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);

        var commandText = $"SELECT * FROM {dataTable.TableName}";

        // Act
        await dapperContext.DoQueryWithConnectionAsync<int>("connectionStringName", commandText, null, null, true, null, null);
        var sql=await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }
}