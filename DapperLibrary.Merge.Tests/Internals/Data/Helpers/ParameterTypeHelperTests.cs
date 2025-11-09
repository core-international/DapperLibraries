using System.Data;
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Merge.Tests.Data.Helpers;

public class ParameterTypeHelperTests
{
    [Theory]
    [InlineData(true, DbType.Boolean)]
    [InlineData((byte)1, DbType.Byte)]
    [InlineData(123, DbType.Int32)]
    [InlineData(123L, DbType.Int64)]
    [InlineData(123.45f, DbType.Single)]
    [InlineData(123.45d, DbType.Double)]
    [InlineData("hello", DbType.AnsiString)]
    [InlineData(null, DbType.AnsiString)] // Null should return default
    [InlineData('A', DbType.AnsiString)] // char maps to int by default in DbTypeMapper
    public void GetParameterType_ReturnsExpectedDbType(object? input, DbType expectedDbType)
    {
        // Act
        var result = ParameterTypeHelper.GetParameterType(input);

        // Assert
        Assert.Equal(expectedDbType, result);
    }

    [Fact]
    public void GetParameterType_Enum_ReturnsIntDbType()
    {
        // Arrange
        var value = DayOfWeek.Monday;

        // Act
        var result = ParameterTypeHelper.GetParameterType(value);

        // Assert
        Assert.Equal(DbType.Int32, result);
    }

    [Fact]
    public void GetParameterType_DateTimeOffset_ReturnsDateTimeOffset()
    {
        // Arrange
        var value = new DateTimeOffset(2025, 11, 21, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = ParameterTypeHelper.GetParameterType(value);

        // Assert
        Assert.Equal(DbType.DateTimeOffset, result);
    }
}