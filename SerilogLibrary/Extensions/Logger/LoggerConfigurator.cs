using System;
using System.IO;
using System.Reflection;
using System.Text;
using DependencyInjectionLibrary;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog;
using Serilog.Events;
using SerilogLibrary.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using SerilogLoggerFactory = Serilog.Extensions.Logging.SerilogLoggerFactory;

namespace SerilogLibrary.Logger;

public static class LoggerConfigurator
{
    public static void AddSerilog()
    {
        ServiceProviderContainer.Instance.InjectServices += (_, _) =>
        {
            ServiceProviderContainer.Instance.Services.ConfigureLogger(
                ServiceProviderContainer.Instance.Builder,
                ServiceProviderContainer.Instance.Config);
        };
    }

    extension(IServiceCollection services)
    {
        public void ConfigureLogger(ConfigurationBuilder builder,
            IConfigurationRoot config)
        {
            var microsoftLogger = services.ConfigureLogging((DependencyInjectionConfigurationBuilder)builder, 
                config);
            services.AddSingleton(microsoftLogger);
        }

        public ILogger ConfigureLogging(DependencyInjectionConfigurationBuilder builder,
            IConfigurationRoot config)
        {
            builder.Logging = new DependencyInjectionConfigurationBuilder.LoggingBuilder(services);
            builder.Logging.ClearProviders();

            var value = config.GetSection("LogSettings").Value;
            LogSettings? logSettings = null;
            if (value != null)
            {
                logSettings = JsonConvert.DeserializeObject<LogSettingsEx>(value)?.ToLogSetting();
            }

            var flushInterval = logSettings?.FlushInterval ?? new TimeSpan(0, 0, 1);
            string file;
            if (logSettings != null && Path.IsPathRooted(logSettings.Path))
            {
                file = logSettings.Path;
            }
            else
            {
                file = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!,
                    $"{(Assembly.GetEntryAssembly()??Assembly.GetCallingAssembly()).GetName().Name}.log");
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


            builder.Logging.AddSerilog(Log.Logger, true);
            var microsoftLogger = new SerilogLoggerFactory(Log.Logger).CreateLogger<object>();
            return microsoftLogger;
        }
    }
}