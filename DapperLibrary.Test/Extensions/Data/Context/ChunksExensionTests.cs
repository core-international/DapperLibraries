using System.Data;
using System.Data.Common;
using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Progress;
using DapperLibrary.Test.Helpers;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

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
        var logger = Substitute.For<ILogger>();
        var progressNotifier = Substitute.For<IProgressNotifier>();
        var logSavedRows = true;
        var conflictOption = ConflictOption.CompareAllSearchableValues;
        var rowUpdatedHandler = Substitute.For<EventHandler<RowUpdatedEventArgs>>();

        // Act
        await dapperContext.SaveDataTableInChunksAsync(dataTable, batchSize, chunkProgressHandler,
            logger, progressNotifier, logSavedRows, conflictOption, rowUpdatedHandler);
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
        var logger = Substitute.For<ILogger>();
        var progressNotifier = Substitute.For<IProgressNotifier>();
        var logSavedRows = true;
        var conflictOption = ConflictOption.CompareAllSearchableValues;
        var rowUpdatedHandler = Substitute.For<EventHandler<RowUpdatedEventArgs>>();

        // Act
        dapperContext.SaveDataTableInChunks(dataTable, batchSize, chunkProgressHandler,
            logger, progressNotifier, logSavedRows, conflictOption, rowUpdatedHandler);
        var sql = dapperContext.DropTableIfExists(dataTable);

        // Assert
        Assert.True(string.IsNullOrEmpty(sql));
    }
}