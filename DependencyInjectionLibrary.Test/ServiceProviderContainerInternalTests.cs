using DependencyInjectionLibrary.Test.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using LifeCycle = DependencyInjectionLibrary.Enums.LifeCycle;

namespace DependencyInjectionLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class ServiceProviderContainerTests
{
#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void AddClassesToDependencyInjection_Should_Add_Services_Based_On_DependencyInjectionItems()
    {
        // Arrange
        var servicesMock = Substitute.For<IServiceCollection>();
        var builderMock = Substitute.For<DependencyInjectionConfigurationBuilder>();
        var configMock = Substitute.For<IConfigurationRoot>();
        var container = ServiceProviderContainer.Instance;

        container.DependencyInjectionItems = new[]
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
        container.AddClassesToDependencyInjection(servicesMock, builderMock, configMock);
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void InjectServices_Should_Invoke_Event()
    {
        // Arrange
        var container = ServiceProviderContainer.Instance;
        bool eventInvoked = false;

        container.InjectServices += (_, _) => eventInvoked = true;

        // Act
        container.InvokeInjectServices();

        // Assert
#if NET35 || NET40
        Assert.IsTrue(eventInvoked);
#else
        Assert.True(eventInvoked);
#endif
    }
}