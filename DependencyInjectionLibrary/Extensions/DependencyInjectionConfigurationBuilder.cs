using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DependencyInjectionLibrary.Extensions;

public class DependencyInjectionConfigurationBuilder : ConfigurationBuilder
{

    public ILoggingBuilder Logging { get; set; } = null!;

    public sealed class LoggingBuilder : ILoggingBuilder
    {
        public LoggingBuilder(IServiceCollection services)
        {
            Services = services;
        }

        public IServiceCollection Services { get; }
    }
}