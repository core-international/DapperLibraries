using System.Data;
using DapperLibrary.Data.Manipulation;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Manipulation;

public class DataColumnExtenderTests
{
    [Fact]
    public void GetTypeFor_StringColumnWithMaxLengthNegative_ReturnsTextType()
    {
        // Arrange
        var column = new DataColumn("ColumnName", typeof(string))
        {
            MaxLength = -1
        };

        // Act
        var result = column.GetTypeFor("{0} VARCHAR(MAX)", "TEXT");

        // Assert
        Assert.Equal("TEXT", result);
    }

    [Fact]
    public void GetTypeFor_StringColumnWithMaxLengthPositive_ReturnsFormattedType()
    {
        // Arrange
        var column = new DataColumn("ColumnName", typeof(string))
        {
            MaxLength = 50
        };

        // Act
        var result = column.GetTypeFor("{0} VARCHAR({0})", "TEXT");

        // Assert
        Assert.Equal("50 VARCHAR(50)", result);
    }

    [Fact]
    public void GetTypeFor_NullMappedColumnType_ThrowsNotSupportedException()
    {
        // Arrange
        var column = new DataColumn("ColumnName", typeof(int));

        // Act & Assert
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
        Assert.Throws<NotSupportedException>(() => column.GetTypeFor(null, "TEXT"));
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.
    }
}