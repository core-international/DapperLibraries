using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class DeleteRowByPrimaryKeyExtensionTests
{
    [Fact]
    public void DeleteRowByPrimaryKey_InvokesDeleteRowByPrimaryKeyWithConnection()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var tableRow = dataTable.NewRow();
        tableRow["Id"] = 1;
        dataTable.Rows.Add(tableRow);
        dapperContext.CreateDataTableIfNotExists(dataTable);
        dapperContext.Operations.SaveDataTable(dataTable);

        // Act
        dapperContext.DeleteRowByPrimaryKey(tableRow, 100);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task DeleteRowByPrimaryKeyAsync_InvokesDeleteRowByPrimaryKeyWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var tableRow = dataTable.NewRow();
        tableRow["Id"] = 1;
        dataTable.Rows.Add(tableRow);
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);
        await dapperContext.Operations.SaveDataTableAsync(dataTable);

        // Act
        await dapperContext.DeleteRowByPrimaryKeyAsync(tableRow, 100);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public void DeleteRowByPrimaryKeyWithConnection_InvokesExecuteAsyncAndWaitForTask()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var tableRow = dataTable.NewRow();
        tableRow["Id"] = 1;
        dataTable.Rows.Add(tableRow);
        dapperContext.CreateDataTableIfNotExists(dataTable);
        dapperContext.Operations.SaveDataTable(dataTable);

        // Act
        dapperContext["connectionStringName"].DeleteRowByPrimaryKey(tableRow, 100);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task DeleteRowByPrimaryKeyWithConnectionAsync_InvokesDeleteRowsByPrimaryKeysWithConnectionAsync()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var tableRow = dataTable.NewRow();
        tableRow["Id"] = 1;
        dataTable.Rows.Add(tableRow);
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);
        await dapperContext.Operations.SaveDataTableAsync(dataTable);

        // Act
        await dapperContext["connectionStringName"].DeleteRowByPrimaryKeyAsync(tableRow, 100);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }
}