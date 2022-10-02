#if NETFRAMEWORK

using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjectionLibrary.Interfaces
{
    /// <summary>
    /// An interface for configuring logging providers.
    /// </summary>
    public interface ILoggingBuilder
    {
        /// <summary>
        /// Gets the <see cref="IServiceCollection"/> where Logging services are configured.
        /// </summary>
        IServiceCollection Services { get; }
    }
}

#endif