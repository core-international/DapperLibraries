using DependencyInjectionLibrary.Interfaces;
using DependencyInjectionLibrary.Internals;

namespace DependencyInjectionLibrary.Utility;

public class ServiceProviderContainer
{
    private ServiceProviderContainer()
    {
    }

    public static IServiceProviderContainer Instance { get; } = new ServiceProviderContainerInternal();
}