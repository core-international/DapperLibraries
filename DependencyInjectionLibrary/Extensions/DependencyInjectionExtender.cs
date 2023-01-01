using System;
using DependencyInjectionLibrary.Interfaces;
using DependencyInjectionLibrary.Internals;
using DependencyInjectionLibrary.Model;
using DependencyInjectionLibrary.Utility;

namespace DependencyInjectionLibrary.Extensions;

/// <summary>
///     DependencyInjectionExtender class
/// </summary>
public static class DependencyInjectionExtender
{
    /// <summary>
    ///     Configures the dependency injection.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="dependencyInjectionItems">The dependency injection items.</param>
    /// <returns>IServiceProvider.</returns>
    public static IServiceProvider ConfigureDependencyInjection(this Type type,
        params DependencyInjectionItem[] dependencyInjectionItems)
    {
        return ConfigureDependencyInjection(type, out _, dependencyInjectionItems);
    }

    /// <summary>
    /// Configures the dependency injection.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="serviceProviderContainer">The service provider container.</param>
    /// <param name="dependencyInjectionItems">The dependency injection items.</param>
    /// <returns>IServiceProvider.</returns>
    public static IServiceProvider ConfigureDependencyInjection(this Type type, out IServiceProviderContainer serviceProviderContainer,
        params DependencyInjectionItem[] dependencyInjectionItems)
    {
        serviceProviderContainer = ServiceProviderContainer.Instance;
        serviceProviderContainer.DependencyInjectionItems = dependencyInjectionItems;
        serviceProviderContainer.ServiceProvider = new DependencyInjectionUtility().ConfigureDependencyInjection(
            type.Namespace!,
            serviceProviderContainer.AddClassesToDependencyInjection);
        return serviceProviderContainer.ServiceProvider;
    }
}