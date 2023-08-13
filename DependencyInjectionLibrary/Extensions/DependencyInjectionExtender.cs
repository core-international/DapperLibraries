using System;

namespace DependencyInjectionLibrary;

public static class DependencyInjectionExtender
{
    public static IServiceProvider ConfigureDependencyInjection(this Type type,
        params DependencyInjectionItem[] dependencyInjectionItems)
    {
        return ConfigureDependencyInjection(type, out _, dependencyInjectionItems);
    }

    public static IServiceProvider ConfigureDependencyInjection(this Type type, out IServiceProviderContainer serviceProviderContainer,
        params DependencyInjectionItem[] dependencyInjectionItems)
    {
        serviceProviderContainer = ServiceProviderContainer.Instance;
        serviceProviderContainer.DependencyInjectionItems = dependencyInjectionItems;
        serviceProviderContainer.ServiceProvider = new DependencyInjectionUtility().ConfigureDependencyInjection(
            type.Namespace!, serviceProviderContainer.AddClassesToDependencyInjection);
        return serviceProviderContainer.ServiceProvider;
    }
}