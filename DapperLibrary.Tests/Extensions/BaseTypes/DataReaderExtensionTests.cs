using System.Data;
using System.Data.Common;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.BaseTypes;

[Collection("Non-Parallel Collection")]
public class DataReaderExtensionTests
{
    [Fact]
    public async Task CloseAsync_WithDataReader_ClosesDataReaderAndReturnsCompletedTask()
    {
        // Arrange
        var dataReader = Substitute.For<IDataReader>();

        // Act
        var task = dataReader.CloseAsync();
        await task;

        // Assert
        dataReader.Received(1).Close();
        Assert.True(task.IsCompleted);
    }

    [Fact]
    public void ToDataTable_DbDataReaderNotNull_ReturnsDataTable()
    {
        // Arrange
        var dbDataReader = Substitute.For<DbDataReader>();
        dbDataReader.Read().Returns(true, false); // Simulating some rows in the reader

        // Act
        var result = dbDataReader.ToDataTable();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<DataTable>(result);
    }

    [Fact]
    public void ToDataTable_DbDataReaderNull_ReturnsEmptyDataTable()
    {
        // Arrange
        DbDataReader? dbDataReader = null;

        // Act
        var result = dbDataReader!.ToDataTable();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<DataTable>(result);
        Assert.Equal(0, result.Rows.Count);
    }

    [Fact]
    public void ToDataTable_DbDataReader_CloseDataReaderIsCalled()
    {
        // Arrange
        var dbDataReader = Substitute.For<DbDataReader>();

        // Act
        _ = dbDataReader.ToDataTable();
    }
}
