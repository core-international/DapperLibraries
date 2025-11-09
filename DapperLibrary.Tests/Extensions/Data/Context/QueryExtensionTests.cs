using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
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
        ((DapperContext)dapperContext).WithDynamicParameters.DoQuery<int>(commandText);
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
        ((DapperContext)dapperContext).WithDynamicParametersAndConnection.Query<int>("connectionStringName", commandText, null);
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
        await ((DapperContext)dapperContext).WithDynamicParameters.QueryAsync<int>(commandText, null);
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
        await ((DapperContext)dapperContext).WithDynamicParametersAndConnection.DoQueryAsync<int>("connectionStringName", commandText);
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
        await ((DapperContext)dapperContext).WithDynamicParametersAndConnection.DoQueryAsync<int>("connectionStringName", commandText, null, null, true, null, null);
        var sql=await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }
}