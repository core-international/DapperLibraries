using DependencyInjectionLibrary.Test.Model;
using NSubstitute;
using LifeCycle = DependencyInjectionLibrary.Enums.LifeCycle;

namespace DependencyInjectionLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class DependencyInjectionExtenderTests
{
#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ConfigureDependencyInjection_Should_Configure_ServiceProvider_Container_And_Return_ServiceProvider()
    {
        // Arrange
        var type = typeof(DependencyInjectionExtenderTests);
        var serviceProviderContainerMock = Substitute.For<IServiceProviderContainer>();
        serviceProviderContainerMock.DependencyInjectionItems = new[]
        {
            new DependencyInjectionItem
            {
                BaseType = typeof(ISomeService),
                ConcreteType = typeof(SomeServiceImplementation),
                LifeCycle = LifeCycle.Scoped
            },
            // Add more items as needed
        };

        // Act
        var serviceProvider = type.ConfigureDependencyInjection(serviceProviderContainerMock.DependencyInjectionItems);
        // Assert
#if NET40
        Assert.IsTrue(serviceProvider != null);
#elif !NET35
        Assert.NotNull(serviceProvider);
#endif
    }
}