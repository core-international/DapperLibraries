using System;
using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Interfaces;
using DependencyInjectionLibrary.Model;
using DependencyInjectionLibrary.Model.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjectionLibrary.Internals;

internal class ServiceProviderContainerInternal : IServiceProviderContainer
{

    public IServiceProvider ServiceProvider { get; set; } = null!;

    public IServiceCollection Services { get; set; } = null!;

    public DependencyInjectionItem[] DependencyInjectionItems { get; set; } = null!;

    public void AddClassesToDependencyInjection(IServiceCollection services,
        DependencyInjectionConfigurationBuilder builder, IConfigurationRoot config)
    {
        Builder = builder;
        Config = config;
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

        Services = services;
        InjectServices?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? InjectServices;

    public void InvokeInjectServices()
    {
        InjectServices?.Invoke(this, EventArgs.Empty);
    }

    public IConfigurationRoot Config { get; private set; } = null!;

    public ConfigurationBuilder Builder { get; private set; } = null!;
}