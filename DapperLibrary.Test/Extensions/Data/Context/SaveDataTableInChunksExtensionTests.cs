using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class SaveDataTableInChunksExtensionTests
{
    [Fact]
    public void SaveDataTableInChunks_InvokesSaveDataTableInChunksWithConnection()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();

        // Act
        dapperContext.SaveDataTableInChunks(dataTable, 10);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.True(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task SaveDataTableInChunksAsync_InvokesSaveDataTableInChunksWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();

        // Act
        await dapperContext.SaveDataTableInChunksAsync(dataTable, 10);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.True(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public void SaveDataTableInChunksWithConnection_InvokesExecuteAsyncAndWaitForTask()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();

        // Act
        dapperContext.SaveDataTableInChunksWithConnection("connectionStringName", dataTable, 10);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.True(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task SaveDataTableInChunksWithConnectionAsync_InvokesSaveTableInChunksWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();

        // Act
        await dapperContext.SaveDataTableInChunksWithConnectionAsync("connectionStringName", dataTable, 10);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.True(string.IsNullOrEmpty(sql));
    }
}