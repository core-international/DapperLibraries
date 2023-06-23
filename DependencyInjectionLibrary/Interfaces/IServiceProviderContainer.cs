using System;
using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjectionLibrary.Interfaces;

public interface IServiceProviderContainer
{
    IConfigurationRoot Config { get; }

    ConfigurationBuilder Builder { get; }
    
    IServiceProvider ServiceProvider { get; set; }

    IServiceCollection Services { get; set; }

    DependencyInjectionItem[] DependencyInjectionItems { get; set; }

    void AddClassesToDependencyInjection(IServiceCollection services,
        DependencyInjectionConfigurationBuilder builder, IConfigurationRoot config);

    event EventHandler InjectServices;

    void InvokeInjectServices();
}