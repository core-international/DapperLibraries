using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class ChunksExensionTests
{
    [Fact]
    public async Task SaveDataTableInChunksAsync_DoesIt()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var batchSize = 10;
        var chunkProgressHandler = Substitute.For<EventHandler<ValueEventArgs<int>>>();
        var logSavedRows = true;
        var conflictOption = ConflictOption.CompareAllSearchableValues;
        var rowUpdatedHandler = Substitute.For<EventHandler<RowUpdatedEventArgs>>();

        // Act
        await dapperContext.SaveDataTableInChunksAsync(dataTable, batchSize, chunkProgressHandler,
            logSavedRows, conflictOption, rowUpdatedHandler);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.True(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public void SaveDataTableInChunks_DoesIt()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        var batchSize = 10;
        var chunkProgressHandler = Substitute.For<EventHandler<ValueEventArgs<int>>>();
        var logSavedRows = true;
        var conflictOption = ConflictOption.CompareAllSearchableValues;
        var rowUpdatedHandler = Substitute.For<EventHandler<RowUpdatedEventArgs>>();

        // Act
        dapperContext.SaveDataTableInChunks(dataTable, batchSize, chunkProgressHandler,
            logSavedRows, conflictOption, rowUpdatedHandler);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.True(string.IsNullOrEmpty(sql));
    }
}