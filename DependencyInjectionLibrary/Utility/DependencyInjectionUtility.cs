using System;
using System.IO;
using System.Reflection;
using DependencyInjectionLibrary.Extensions;
#if NETSTANDARD
using System.Text;
using DependencyInjectionLibrary.Internals;
#endif
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjectionLibrary.Utility;

/// <summary>
///     DependencyInjectionUtility class.
/// </summary>
public class DependencyInjectionUtility
{
    /// <summary>
    ///     The builder
    /// </summary>
    private DependencyInjectionConfigurationBuilder _builder = null!;

    /// <summary>
    ///     The configuration
    /// </summary>
    private IConfigurationRoot _config = null!;

    /// <summary>
    /// Gets the services.
    /// </summary>
    /// <value>
    /// The services.
    /// </value>
    public ServiceCollection Services { get; private set; } = null!;

    /// <summary>
    ///     Gets the service provider.
    /// </summary>
    /// <value>The service provider.</value>
    public IServiceProvider ServiceProvider { get; private set; } = null!;

    /// <summary>
    ///     Gets the configuration.
    /// </summary>
    /// <value>The configuration.</value>
    public IConfiguration Configuration { get; private set; } = null!;

    /// <summary>
    ///     Configures the dependency injection.
    /// </summary>
    /// <param name="variable">The variable.</param>
    /// <param name="addClassesToDependencyInjection">The add classes to dependency injection.</param>
    /// <returns>IServiceProvider.</returns>
    public IServiceProvider ConfigureDependencyInjection(string variable,
        Action<IServiceCollection, DependencyInjectionConfigurationBuilder, IConfigurationRoot>?
            addClassesToDependencyInjection = null)
    {
        var json = GetJsonConfiguration(variable);

        _builder = new DependencyInjectionConfigurationBuilder();
        var builder = _builder.AddInMemoryCollection(JsonConfigurationParser.Parse(json));
#if !NET35 && !NET40 && !NET45  && !NET461 
        builder = _builder.AddJsonStream(new MemoryStreamDisposedAtCollection(System.Text.Encoding.ASCII.GetBytes(json)));
#endif
#if NET40
        builder = _builder.AddJsonFile(GetJsonPath(variable));
#endif
        _config = builder.Build();


        Services = new ServiceCollection();
        ConfigureServices(Services, addClassesToDependencyInjection);

        ServiceProvider = Services.BuildServiceProvider();

        Configuration = _builder.Build();
        return ServiceProvider;
    }

    /// <summary>
    ///     Gets the json configuration.
    /// </summary>
    /// <param name="variable">The variable.</param>
    /// <returns>System.String.</returns>
    public static string GetJsonConfiguration(string variable)
    {
        var combine = GetJsonPath(variable);

        if (File.Exists(combine))
        {
            return File.ReadAllText(combine);
        }

        return string.Empty;
    }

    /// <summary>
    /// Gets the json path.
    /// </summary>
    /// <param name="variable">The variable.</param>
    /// <returns>System.String.</returns>
    public static string GetJsonPath(string variable)
    {
        var directoryName = string.IsNullOrEmpty(Environment.GetEnvironmentVariable(variable))
            ? Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
            : Environment.GetEnvironmentVariable(variable);
        var combine = Path.Combine(directoryName!, "appsettings.json");
        return combine;
    }

    /// <summary>
    ///     Configures the services.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="addClassesToDependencyInjection">The add classes to dependency injection.</param>
    private void ConfigureServices(IServiceCollection services,
        Action<IServiceCollection, DependencyInjectionConfigurationBuilder, IConfigurationRoot>?
            addClassesToDependencyInjection)
    {
        if (addClassesToDependencyInjection != null)
        {
            addClassesToDependencyInjection.Invoke(services, _builder, _config);
        }

        services.AddSingleton<IConfiguration>(_config!);
    }
}