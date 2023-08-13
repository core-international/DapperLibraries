using System.Globalization;
using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class ContextExtensionTests
{
    [Fact]
    public void ValueAsString_Null_Returns_NULL()
    {
        // Arrange
        var database = MockedSqlDapperContext.GetInstance();

        // Act
        var result = database.ValueAsString(null);

        // Assert
        Assert.Equal("NULL", result);
    }

    [Theory]
    [InlineData("2024-02-06T12:00:00+00:00", "'06/02/2024 12:00:00 +00:00'")]
    [InlineData("2024-02-06T12:00:00+02:00", "'06/02/2024 12:00:00 +02:00'")]
    public void ValueAsString_DateTimeOffset_Returns_Correct_String(string input, string expected)
    {
        // Arrange
        var database = MockedSqlDapperContext.GetInstance();
        var value = DateTimeOffset.Parse(input, CultureInfo.InvariantCulture);

        // Act
        var result = database.ValueAsString(value);

        // Assert
        Assert.Equal(expected, result);
    }

    // Add more test methods for other cases...

}