using DapperLibrary.Wrappers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Internals;

public class ServiceProviderWrapperTests
{
    [Fact]
    public void GetService_RaisesServiceReturnedEvent()
    {
        // Arrange
        var innerProvider = Substitute.For<IServiceProvider>();
        var serviceProviderWrapper = new ServiceProviderWrapper(innerProvider);
        var serviceType = typeof(object);
        var expectedService = new object();
        ServiceReturnedEventArgs? capturedEventArgs = null;
        serviceProviderWrapper.ServiceReturned += (_, args) => capturedEventArgs = args;
        innerProvider.GetService(serviceType).Returns(expectedService);

        // Act
        var result = serviceProviderWrapper.GetService(serviceType);

        // Assert
        Assert.Equal(expectedService, result);
        Assert.NotNull(capturedEventArgs);
        Assert.Equal(expectedService, capturedEventArgs!.ServiceCreated);
    }
}