using Xunit;

namespace DapperLibrary.Tests.Model;

public class ServiceReturnedEventArgsTests
{
    [Fact]
    public void Constructor_WithValidParameters_PropertiesAreSet()
    {
        // Arrange
        var serviceInstance = new object();

        // Act
        var eventArgs = new ServiceReturnedEventArgs(serviceInstance);

        // Assert
        Assert.NotNull(eventArgs);
        Assert.Equal(serviceInstance, eventArgs.ServiceCreated);
    }
}