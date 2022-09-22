using System.Reflection;
using System.Text;
using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Internals;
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
        var builder = _builder.AddJsonStream(new MemoryStreamDisposedAtCollection(Encoding.ASCII.GetBytes(json)));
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
        var directoryName = string.IsNullOrEmpty(Environment.GetEnvironmentVariable(variable))
            ? Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
            : Environment.GetEnvironmentVariable(variable);
        return File.ReadAllText(Path.Combine(directoryName!, "appsettings.json"));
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