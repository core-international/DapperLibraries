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

public class DependencyInjectionUtility
{
    private DependencyInjectionConfigurationBuilder _builder = null!;

    private IConfigurationRoot _config = null!;

    public ServiceCollection Services { get; private set; } = null!;

    public IServiceProvider ServiceProvider { get; private set; } = null!;

    public IConfiguration Configuration { get; private set; } = null!;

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

    public static string GetJsonConfiguration(string variable)
    {
        var combine = GetJsonPath(variable);

        if (File.Exists(combine))
        {
            return File.ReadAllText(combine);
        }

        return string.Empty;
    }

    public static string GetJsonPath(string variable)
    {
        var directoryName = string.IsNullOrEmpty(Environment.GetEnvironmentVariable(variable))
            ? Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
            : Environment.GetEnvironmentVariable(variable);
        var combine = Path.Combine(directoryName!, "appsettings.json");
        return combine;
    }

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