using System.Reflection;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog;
using Serilog.Events;
using SerilogLibrary.Model.Logging;
using Serilog.Extensions.Logging;

using System;
using System.IO;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SerilogLoggerFactory = Serilog.Extensions.Logging.SerilogLoggerFactory;

namespace SerilogLibrary.Extensions.Logger;

extern alias di;

/// <summary>
///     LoggerConfigurator class.
/// </summary>
public static class LoggerConfigurator
{
    public static void AddSerilog()
    {
        di::DependencyInjectionLibrary.Utility.ServiceProviderContainer.Instance.InjectServices += (_, _) =>
        {
            di::DependencyInjectionLibrary.Utility.ServiceProviderContainer.Instance.Services.ConfigureLogger(di::DependencyInjectionLibrary.Utility.ServiceProviderContainer.Instance.Builder,
                di::DependencyInjectionLibrary.Utility.ServiceProviderContainer.Instance.Config);
        };
    }

    /// <summary>
    ///     Configures the logger.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="builder">The builder.</param>
    /// <param name="config">The configuration.</param>
    public static void ConfigureLogger(this IServiceCollection services,
        ConfigurationBuilder builder,
        IConfigurationRoot config)
    {
        var microsoftLogger = services.ConfigureLogging((di::DependencyInjectionLibrary.Extensions.DependencyInjectionConfigurationBuilder)builder, config);
        services.AddSingleton(microsoftLogger);
    }

    /// <summary>
    ///     Configures the logging.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="builder">The builder.</param>
    /// <param name="config">The configuration.</param>
    /// <returns>ILogger.</returns>
    public static Microsoft.Extensions.Logging.ILogger ConfigureLogging(this IServiceCollection services,
        di::DependencyInjectionLibrary.Extensions.DependencyInjectionConfigurationBuilder builder,
        IConfigurationRoot config)
    {
        builder.Logging = new di::DependencyInjectionLibrary.Extensions.DependencyInjectionConfigurationBuilder.LoggingBuilder(services);
        builder.Logging.ClearProviders();

        var logSettings = JsonConvert.DeserializeObject<LogSettingsEx>(config.GetSection("LogSettings").Value).ToLogSetting();
        var flushInterval = logSettings?.FlushInterval ?? new TimeSpan(0, 0, 1);
        string file;
        if (logSettings != null && Path.IsPathRooted(logSettings.Path))
        {
            file = logSettings.Path;
        }
        else
        {
            file = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!,
                $"{Assembly.GetEntryAssembly()!.GetName().Name}.log");
        }

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(logSettings?.LogLevel ?? LogEventLevel.Error)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.File(file, flushToDiskInterval: flushInterval, encoding: Encoding.UTF8,
                rollingInterval: (int)(logSettings?.RollingInterval ?? default) > 0
                    ? logSettings!.RollingInterval
                    : RollingInterval.Day,
                retainedFileCountLimit: (logSettings?.RetainedFileCountLimit ?? 0) > 0
                    ? logSettings!.RetainedFileCountLimit
                    : 22)
            .CreateLogger();
        builder.Logging.AddSerilog(Log.Logger,dispose: true);
        var microsoftLogger = new SerilogLoggerFactory(Log.Logger).CreateLogger<object>();
        return microsoftLogger;
    }
}