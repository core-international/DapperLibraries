using Xunit;

namespace DapperLibrary.Tests.Exceptions;

public class DataTableCompareExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_SetsMessage()
    {
        // Arrange
        var message = "Custom exception message";

        // Act
        var exception = new DataTableCompareException(message);

        // Assert
        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public void Constructor_WithNullMessage_SetsGenericMessage()
    {
        // Act
        var exception = new DataTableCompareException(null);

        // Assert
        Assert.NotNull(exception.Message);
    }
}