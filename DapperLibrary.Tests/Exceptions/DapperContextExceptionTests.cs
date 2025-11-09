using Xunit;

namespace DapperLibrary.Tests.Exceptions;

public class DapperContextExceptionTests
{
    [Fact]
    public void Constructor_WithException_SetsMessageAndInnerException()
    {
        // Arrange
        var innerException = new Exception("Inner exception message");

        // Act
        var exception = new DapperContextException(innerException);

        // Assert
        Assert.Equal(innerException.Message, exception.Message);
        Assert.Same(innerException, exception.InnerException);
    }

    [Fact]
    public void Constructor_WithMessage_SetsMessage()
    {
        // Arrange
        var message = "Custom exception message";

        // Act
        var exception = new DapperContextException(message);

        // Assert
        Assert.Equal(message, exception.Message);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public void Constructor_WithMessageAndInnerException_SetsMessageAndInnerException()
    {
        // Arrange
        var innerException = new Exception("Inner exception message");
        var message = "Custom exception message";

        // Act
        var exception = new DapperContextException(message, innerException);

        // Assert
        Assert.Equal(message, exception.Message);
        Assert.Same(innerException, exception.InnerException);
    }
}