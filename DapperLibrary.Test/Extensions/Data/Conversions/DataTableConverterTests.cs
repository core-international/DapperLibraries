using DapperLibrary.Data.Conversion;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Conversions;

public class DataTableConverterTests
{
    [Fact]
    public void ToChunks_WithUnchangedDataTable_ShouldReturnMultipleChunks()
    {
        // Arrange
        var originalTable = TestDataTableHelper.GetInMemoryDataTable();
        var batchSize = 10;

        // Act
        var result = originalTable.ToChunks(batchSize);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(originalTable.TableName + "_1", result[0].TableName);
        Assert.Equal(originalTable.TableName + "_2", result[1].TableName);
        Assert.Equal(batchSize, result[0].Rows.Count);
        Assert.Equal(originalTable.Rows.Count - batchSize, result[1].Rows.Count);
    }

    [Fact]
    public void ToChunks_WithChangedDataTable_ShouldReturnMultipleChunks()
    {
        // Arrange
        var originalTable = TestDataTableHelper.CreateDataTableWithChanges();
        var batchSize = 10;

        // Act
        var result = originalTable.ToChunks(batchSize);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(originalTable.TableName + "_1", result[0].TableName);
        Assert.Equal(originalTable.TableName + "_2", result[1].TableName);
    }
}