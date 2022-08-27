using System.Reflection;
using System.Text;
using DependencyInjectionLibrary.Model.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DependencyInjectionLibrary.Extensions.Logger;

/// <summary>
///     LoggerConfigurator class.
/// </summary>
public static class LoggerConfigurator
{
    /// <summary>
    ///     Configures the logger.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="builder">The builder.</param>
    /// <param name="config">The configuration.</param>
    public static void ConfigureLogger(this IServiceCollection services,
        DependencyInjectionConfigurationBuilder builder,
        IConfigurationRoot config)
    {
        var microsoftLogger = services.ConfigureLogging(builder, config);
        services.AddSingleton(microsoftLogger);
    }

    /// <summary>
    ///     Configures the logging.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="builder">The builder.</param>
    /// <param name="config">The configuration.</param>
    /// <returns>ILogger.</returns>
    public static ILogger ConfigureLogging(this IServiceCollection services,
        DependencyInjectionConfigurationBuilder builder,
        IConfigurationRoot config)
    {
        builder.Logging = new DependencyInjectionConfigurationBuilder.LoggingBuilder(services);
        builder.Logging.ClearProviders();

        var logSettings = config.GetSection("LogSettings").Get<LogSettings>();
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
        builder.Logging.AddSerilog(dispose: true);
        var microsoftLogger = new SerilogLoggerFactory(Log.Logger).CreateLogger<object>();
        return microsoftLogger;
    }
}