using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
#if NET8_0_OR_GREATER
using Microsoft.Extensions.Hosting;
#endif
using DapperLibrary.Factory;
#if !NET8_0_OR_GREATER && !NET35 && !NET40 && !NET45
using ConfigurationManager = Microsoft.Extensions.Configuration.ConfigurationManager;
#endif

namespace DapperLibrary.Extensions.DependencyInjection;

public static class DapperContextExtension
{
#if NET8_0_OR_GREATER
    public static void UseDapperContext(this IHostApplicationBuilder builder, CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses)
    {
        var services = builder.Services;
        UseDapperContext(services, builder.Configuration, closeConnection);
    }
#endif

    public static void UseDapperContext(this IServiceCollection services,
#if NET8_0_OR_GREATER
        IConfigurationManager configuration,
#elif NET35 || NET40 || NET45
        IConfiguration configuration,
#else
        ConfigurationManager configuration,
#endif
        CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses)
    {
        DapperConfigurationManager.GetDapperConnectionStringSettings.Add(() =>
            {
                var dictionary = new SafeDictionary<string, DapperConnectionStringSettings>();
                var section = configuration.GetSection("ConnectionStrings");
                foreach (var child in section.GetChildren())
                {
                    var s = configuration?.GetSection("ConnectionStrings")[child.Key];
                    if (s != null)
                    {
                        dictionary.Add(child.Key, new DapperConnectionStringSettings(child.Key, s));
                    }
                }
                var complexSection = configuration?.GetSection("ConnectionStringsWithProvider");
                if (complexSection != null)
                {
                    foreach (var child in complexSection.GetChildren())
                    {
                        var cs = child.GetSection("ConnectionString").Value;
                        var provider = child.GetSection("ProviderName").Value;

                        if (!string.IsNullOrEmpty(cs))
                        {
                            dictionary.Add(child.Key,
                                new DapperConnectionStringSettings(child.Key, cs, provider));
                        }
                    }
                }

                return dictionary;
            });
        services.AddSingleton<IDapperContextFactory>(provider => DapperContextFactory.Instance);
#pragma warning disable CS8603 // Type or member is obsolete
        services.AddScoped<IDapperContext>(provider => DapperContextFactory.Instance.CreateDapperContext(closeConnection));
#pragma warning restore CS8603 // Type or member is obsolete
    }

#if NET35 || NET40 || NET45
    public static string? GetConnectionString(this IConfiguration configuration, string name)
    {
        return configuration?.GetSection("ConnectionStrings")[name];
    }
#endif
}