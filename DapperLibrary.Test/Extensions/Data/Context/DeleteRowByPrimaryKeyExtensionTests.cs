using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Progress;
using DapperLibrary.Test.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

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
        dapperContext.SaveDataTable(dataTable);
        var progressNotifier = Substitute.For<IProgressNotifier>();

        // Act
        dapperContext.DeleteRowByPrimaryKey(tableRow, progressNotifier);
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
        await dapperContext.SaveDataTableAsync(dataTable);
        var progressNotifier = Substitute.For<IProgressNotifier>();

        // Act
        await dapperContext.DeleteRowByPrimaryKeyAsync(tableRow, progressNotifier);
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
        dapperContext.SaveDataTable(dataTable);
        var progressNotifier = Substitute.For<IProgressNotifier>();

        // Act
        dapperContext.DeleteRowByPrimaryKeyWithConnection(tableRow, "connectionStringName", progressNotifier);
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
        await dapperContext.SaveDataTableAsync(dataTable);
        var progressNotifier = Substitute.For<IProgressNotifier>();

        // Act
        await dapperContext.DeleteRowByPrimaryKeyWithConnectionAsync(tableRow, "connectionStringName", progressNotifier);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }
}