using DependencyInjectionLibrary.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
#if !NETFRAMEWORK
using Microsoft.Extensions.Logging;
#else
using ILoggingBuilder = DependencyInjectionLibrary.Interfaces.ILoggingBuilder;
#endif

namespace DependencyInjectionLibrary.Extensions;

/// <summary>
///     DependencyInjectionConfigurationBuilder class.
/// </summary>
/// <seealso cref="Microsoft.Extensions.Configuration.ConfigurationBuilder" />
public class DependencyInjectionConfigurationBuilder : ConfigurationBuilder
{
#if !NET35

    /// <summary>
    ///     A collection of logging providers for the application to compose. This is useful for adding new logging providers.
    /// </summary>
    /// <value>The logging.</value>
    public ILoggingBuilder Logging { get; set; } = null!;

    /// <summary>
    ///     LoggingBuilder class.
    /// </summary>
    /// <seealso cref="ILoggingBuilder" />
    public sealed class LoggingBuilder : ILoggingBuilder
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="LoggingBuilder" /> class.
        /// </summary>
        /// <param name="services">The services.</param>
        public LoggingBuilder(IServiceCollection services)
        {
            Services = services;
        }

        /// <summary>
        ///     Gets the <see cref="T:Microsoft.Extensions.DependencyInjection.IServiceCollection" /> where Logging services are
        ///     configured.
        /// </summary>
        /// <value>The services.</value>
        public IServiceCollection Services { get; }
    }
#endif
}