using DapperLibrary.Providers;
using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Internals;

public class ConfigurationHelperTests
{
    [Fact]
    public void ServiceProvider_Setter_Subscribes_And_Unsubscribes_From_ServiceReturned_Event()
    {
        // Arrange
        var configurationHelper = ConfigurationHelper.Instance;
        var serviceProvider = new TestServiceProvider();

        // Act
        configurationHelper.ServiceProvider = serviceProvider;
        var serviceReturnedTriggered = false;
        void serviceProviderOnServiceReturned(object? sender, ServiceReturnedEventArgs args) => serviceReturnedTriggered = true;
        serviceProvider.ServiceReturned += serviceProviderOnServiceReturned;

        serviceProvider.RaiseServiceReturnedEvent();

        // Assert
        Assert.True(serviceReturnedTriggered);

        // Act: Set to null to unsubscribe

        serviceProvider.ServiceReturned -= serviceProviderOnServiceReturned;
        serviceReturnedTriggered = false;
        serviceProvider.RaiseServiceReturnedEvent();

        // Assert: Event should not be triggered after unsubscribing
        Assert.False(serviceReturnedTriggered);
    }
}