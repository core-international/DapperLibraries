using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Extensions.Logger;
using DependencyInjectionLibrary.Interfaces;
using DependencyInjectionLibrary.Model;
using DependencyInjectionLibrary.Model.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjectionLibrary.Internals;

/// <summary>
///     ServiceProviderContainer class.
/// </summary>
/// <seealso cref="DependencyInjectionLibrary.Interfaces.IServiceProviderContainer" />
internal class ServiceProviderContainer : IServiceProviderContainer
{
    /// <summary>
    ///     Gets or sets the service provider.
    /// </summary>
    /// <value>The service provider.</value>
    public IServiceProvider ServiceProvider { get; set; } = null!;

    /// <summary>
    ///     Gets or sets the dependency injection items.
    /// </summary>
    /// <value>The dependency injection items.</value>
    public DependencyInjectionItem[] DependencyInjectionItems { get; set; } = null!;

    /// <summary>
    ///     Adds the classes to dependency injection.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="builder">The builder.</param>
    /// <param name="config">The configuration.</param>
    public void AddClassesToDependencyInjection(IServiceCollection services,
        DependencyInjectionConfigurationBuilder builder, IConfigurationRoot config)
    {
        foreach (var dependencyInjectionItem in DependencyInjectionItems)
        {
            switch (dependencyInjectionItem.LifeCycle)
            {
                case LifeCycle.Scoped:
                    services.AddScoped(dependencyInjectionItem.BaseType, dependencyInjectionItem.ConcreteType);
                    break;
                case LifeCycle.Transient:
                    services.AddTransient(dependencyInjectionItem.BaseType, dependencyInjectionItem.ConcreteType);
                    break;
                case LifeCycle.Singleton:
                    services.AddSingleton(dependencyInjectionItem.BaseType, dependencyInjectionItem.ConcreteType);
                    break;
            }
        }

        services.ConfigureLogger(builder, config);
    }
}