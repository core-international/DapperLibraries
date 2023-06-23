using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Model;
using DependencyInjectionLibrary.Model.Enums;
using DependencyInjectionLibrary.Utility;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace DependencyInjectionLibrary.Test;

public class ServiceProviderContainerTests
{
    [Fact]
    public void AddClassesToDependencyInjection_Should_Add_Services_Based_On_DependencyInjectionItems()
    {
        // Arrange
        var servicesMock = new Mock<IServiceCollection>();
        var builderMock = new Mock<DependencyInjectionConfigurationBuilder>();
        var configMock = new Mock<IConfigurationRoot>();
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
        container.AddClassesToDependencyInjection(servicesMock.Object, builderMock.Object, configMock.Object);
    }

    [Fact]
    public void InjectServices_Should_Invoke_Event()
    {
        // Arrange
        var container = ServiceProviderContainer.Instance;
        bool eventInvoked = false;

        container.InjectServices += (sender, args) => eventInvoked = true;

        // Act
        container.InvokeInjectServices();

        // Assert
        Assert.True(eventInvoked);
    }
}