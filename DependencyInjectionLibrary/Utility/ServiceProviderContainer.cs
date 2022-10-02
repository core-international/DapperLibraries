using DependencyInjectionLibrary.Interfaces;
using DependencyInjectionLibrary.Internals;

namespace DependencyInjectionLibrary.Utility;

/// <summary>
/// Class ServiceProviderContainer.
/// </summary>
public class ServiceProviderContainer
{
    /// <summary>
    /// Prevents a default instance of the <see cref="ServiceProviderContainer"/> class from being created.
    /// </summary>
    private ServiceProviderContainer()
    {
    }

    /// <summary>
    /// Gets the instance.
    /// </summary>
    /// <value>The instance.</value>
    public static IServiceProviderContainer Instance { get; } = new ServiceProviderContainerInternal();
}