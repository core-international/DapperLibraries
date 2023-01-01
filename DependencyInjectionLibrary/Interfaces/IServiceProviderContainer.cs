using System;
using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjectionLibrary.Interfaces;

/// <summary>
///     IServiceProviderContainer interface
/// </summary>
public interface IServiceProviderContainer
{
    /// <summary>
    /// Gets the configuration.
    /// </summary>
    /// <value>The configuration.</value>
    IConfigurationRoot Config { get; }

    /// <summary>
    /// Gets the builder.
    /// </summary>
    /// <value>The builder.</value>
    ConfigurationBuilder Builder { get; }
    
    /// <summary>
    ///     Gets or sets the service provider.
    /// </summary>
    /// <value>The service provider.</value>
    IServiceProvider ServiceProvider { get; set; }

    /// <summary>
    /// Gets or sets the services.
    /// </summary>
    /// <value>The services.</value>
    IServiceCollection Services { get; set; }

    /// <summary>
    ///     Gets or sets the dependency injection items.
    /// </summary>
    /// <value>The dependency injection items.</value>
    DependencyInjectionItem[] DependencyInjectionItems { get; set; }

    /// <summary>
    ///     Adds the classes to dependency injection.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="builder">The builder.</param>
    /// <param name="config">The configuration.</param>
    void AddClassesToDependencyInjection(IServiceCollection services,
        DependencyInjectionConfigurationBuilder builder, IConfigurationRoot config);

    /// <summary>
    /// Occurs when [inject services].
    /// </summary>
    event EventHandler InjectServices;
}