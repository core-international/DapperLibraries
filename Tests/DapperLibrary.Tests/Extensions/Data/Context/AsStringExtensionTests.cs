using System.Globalization;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class AsStringExtensionTests
{
    [Fact]
    public void ValueAsString_Null_Returns_NULL()
    {
        // Arrange
        var database = MockedSqlDapperContext.GetInstance();

        // Act
        var result = AsStringExtension.ValueAsString(database, null);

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
        var previousCulture = CultureInfo.CurrentCulture;

        // Act
        string result;
        try
        {
            // The offset is formatted with the current culture.
            CultureInfo.CurrentCulture = new CultureInfo("it-IT", false);
            result = AsStringExtension.ValueAsString(database, value);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }

        // Assert
        Assert.Equal(expected, result);
    }

    // Add more test methods for other cases...

}