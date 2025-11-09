using System;

namespace DependencyInjectionLibrary;

public static class DependencyInjectionExtender
{
    extension(Type type)
    {
        public IServiceProvider ConfigureDependencyInjection(params DependencyInjectionItem[] 
            dependencyInjectionItems)
        {
            return ConfigureDependencyInjection(type, out _, dependencyInjectionItems);
        }

        public IServiceProvider ConfigureDependencyInjection(out IServiceProviderContainer 
                serviceProviderContainer, params DependencyInjectionItem[] dependencyInjectionItems)
        {
            serviceProviderContainer = ServiceProviderContainer.Instance;
            serviceProviderContainer.DependencyInjectionItems = dependencyInjectionItems;
            serviceProviderContainer.ServiceProvider = 
                new DependencyInjectionUtility().ConfigureDependencyInjection(
                    type.Namespace!, serviceProviderContainer.AddClassesToDependencyInjection);
            return serviceProviderContainer.ServiceProvider;
        }
    }
}