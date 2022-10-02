#if NET45
using Microsoft.Extensions.Logging;

namespace SerilogLibrary.Logger
{
    /// <summary>
    /// A dynamically-modifiable collection of <see cref="T:Microsoft.Extensions.Logging.ILoggerProvider" />s.
    /// </summary>
    public class LoggerProviderCollection : IDisposable
    {
        private volatile ILoggerProvider[] _providers = new ILoggerProvider[0];

        /// <summary>
        /// Add <paramref name="provider" /> to the collection.
        /// </summary>
        /// <param name="provider">A logger provider.</param>
        public void AddProvider(ILoggerProvider provider)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider));
            ILoggerProvider[] providers;
            ILoggerProvider[] first;
            ILoggerProvider[] second;
            do
            {
                providers = this._providers;
                first = providers;
                second = new ILoggerProvider[1] { provider };
            }
            while (Interlocked.CompareExchange<ILoggerProvider[]>(ref this._providers, ((IEnumerable<ILoggerProvider>)first).Concat<ILoggerProvider>((IEnumerable<ILoggerProvider>)second).ToArray<ILoggerProvider>(), providers) != providers);
        }

        /// <summary>Get the currently-active providers.</summary>
        /// <remarks>
        /// If the collection has been disposed, we'll leave the individual
        /// providers with the job of throwing <see cref="T:System.ObjectDisposedException" />.
        /// </remarks>
        public IEnumerable<ILoggerProvider> Providers => (IEnumerable<ILoggerProvider>)this._providers;

        /// <inheritdoc cref="T:System.IDisposable" />
        public void Dispose()
        {
            foreach (IDisposable provider in this._providers)
                provider.Dispose();
        }
    }
}
#endif