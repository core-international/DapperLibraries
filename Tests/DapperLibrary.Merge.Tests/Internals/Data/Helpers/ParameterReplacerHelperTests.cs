using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Merge.Tests.Data.Helpers;

public class ParameterReplacerHelperTests
{
    [Fact]
    public void GetAsParameterIndex_ReturnsEscapedIndex()
    {
        // Arrange
        var index = 5;

        // Act
        var result = ParameterReplacerHelper.GetAsParameterIndex(index);

        // Assert
        Assert.Equal("{5}", result);
    }

    [Fact]
    public void ReplaceAnonymousParameters_ReplacesAllAnonymousParametersWithOffsets()
    {
        // Arrange
        var sql = "A = {?}, B = {?}, C = {?}";
        var offset = 0;

        // Act
        var result = ParameterReplacerHelper.ReplaceAnonymousParameters(sql, ref offset);

        // Assert
        Assert.Equal("A = {0}, B = {1}, C = {2}", result);
        Assert.Equal(3, offset);
    }

    [Fact]
    public void ReplaceToNoOffsetParameters_ReplacesEscapedOffsetToSequentialZeroBased()
    {
        // Arrange
        var sql = "INSERT INTO Table VALUES ({5},{6},{7})";
        var offset = 5;

        // Act
        var result = ParameterReplacerHelper.ReplaceToNoOffsetParameters(sql, offset);

        // Assert
        Assert.Equal("INSERT INTO Table VALUES ({0},{1},{2})", result);
    }

    [Fact]
    public void ReplaceToOffsetParameters_ReplacesSequentialZeroBasedToOffset()
    {
        // Arrange
        var sql = "INSERT INTO Table VALUES ({0},{1},{2})";
        var offset = 5;

        // Act
        var result = ParameterReplacerHelper.ReplaceToOffsetParameters(sql, offset);

        // Assert
        Assert.Equal("INSERT INTO Table VALUES ({5},{6},{7})", result);
    }

    [Fact]
    public void ReplaceAnonymousParameters_EmptyInput_ReturnsNull()
    {
        // Arrange
        string? sql = null;
        var offset = 0;

        // Act
        var result = ParameterReplacerHelper.ReplaceAnonymousParameters(sql, ref offset);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ReplaceToNoOffsetParameters_EmptyInput_ReturnsNull()
    {
        // Act
        var result = ParameterReplacerHelper.ReplaceToNoOffsetParameters(null, 5);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ReplaceToOffsetParameters_EmptyInput_ReturnsNull()
    {
        // Act
        var result = ParameterReplacerHelper.ReplaceToOffsetParameters(null, 5);

        // Assert
        Assert.Null(result);
    }
}