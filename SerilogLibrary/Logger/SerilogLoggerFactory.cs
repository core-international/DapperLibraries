#if NET45
using Microsoft.Extensions.Logging;
using Serilog.Debugging;
using Serilog.Extensions.Logging;

namespace SerilogLibrary.Logger
{
    /// <summary>
    /// A complete Serilog-backed implementation of the .NET Core logging infrastructure.
    /// </summary>
    public class SerilogLoggerFactory : ILoggerFactory, IDisposable
    {
        private readonly LoggerProviderCollection _providerCollection;
        private readonly SerilogLoggerProvider _provider;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:SerilogLibrary.Extensions.Logger.SerilogLoggerFactory" /> class.
        /// </summary>
        /// <param name="logger">The Serilog logger; if not supplied, the static <see cref="T:Serilog.Log" /> will be used.</param>
        /// <param name="dispose">When true, dispose <paramref name="logger" /> when the framework disposes the provider. If the
        /// logger is not specified but <paramref name="dispose" /> is true, the <see cref="M:Serilog.Log.CloseAndFlush" /> method will be
        /// called on the static <see cref="T:Serilog.Log" /> class instead.</param>
        /// <param name="providerCollection">A <see cref="T:Serilog.Extensions.Logging.LoggerProviderCollection" />, for use with <c>WriteTo.Providers()</c>.</param>
        public SerilogLoggerFactory(
          Serilog.ILogger logger = null,
          bool dispose = false,
          LoggerProviderCollection providerCollection = null)
        {
            _provider = new SerilogLoggerProvider(logger, dispose);
            _providerCollection = providerCollection;
        }

        /// <summary>Disposes the provider.</summary>
        public void Dispose() => _provider.Dispose();

        /// <summary>
        /// Creates a new <see cref="T:Microsoft.Extensions.Logging.ILogger" /> instance.
        /// </summary>
        /// <param name="categoryName">The category name for messages produced by the logger.</param>
        /// <returns>
        /// The <see cref="T:Microsoft.Extensions.Logging.ILogger" />.
        /// </returns>
        public ILogger CreateLogger(string categoryName) => _provider.CreateLogger(categoryName);

        /// <summary>
        /// Adds an <see cref="T:Microsoft.Extensions.Logging.ILoggerProvider" /> to the logging system.
        /// </summary>
        /// <param name="provider">The <see cref="T:Microsoft.Extensions.Logging.ILoggerProvider" />.</param>
        public void AddProvider(ILoggerProvider provider)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider));
            if (_providerCollection != null)
                _providerCollection.AddProvider(provider);
            else
                SelfLog.WriteLine("Ignoring added logger provider {0}", provider);
        }
    }
}
#endif