using System;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Model;
#if NET45 || NET461 || NETSTANDARD || NET5_0 || NET6_0 || NET7_0
using Microsoft.Extensions.Configuration;
#endif

namespace DapperLibrary.Providers
{
    /// <summary>
    ///     Class ConfigurationHolder.
    /// </summary>
    public class ConfigurationHolder
    {
        /// <summary>
        ///     The service provider
        /// </summary>
        private IServiceProvider? _serviceProvider;

        /// <summary>
        ///     Initializes static members of the <see cref="ConfigurationHolder" /> class.
        /// </summary>
        static ConfigurationHolder()
        {
            Instance = new ConfigurationHolder();
        }

        /// <summary>
        ///     Prevents a default instance of the <see cref="ConfigurationHolder" /> class from being created.
        /// </summary>
        private ConfigurationHolder()
        {
        }

        /// <summary>
        ///     Gets or sets the configuration.
        /// </summary>
        /// <value>The configuration.</value>
        public IConfiguration Configuration { get; set; } = null!;

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        /// <value>The instance.</value>
        public static ConfigurationHolder Instance { get; }

        /// <summary>
        ///     Gets or sets the service provider.
        /// </summary>
        /// <value>The service provider.</value>
        public IServiceProvider? ServiceProvider
        {
            get => _serviceProvider;
            set
            {
                if (_serviceProvider != null)
                {
                    var serviceProvider = (ServiceProviderWrapper)_serviceProvider;
                    serviceProvider.ServiceReturned -= ServiceProviderWrapper_ServiceReturned;
                }

                if (value != null)
                {
                    var serviceProviderWrapper = new ServiceProviderWrapper(value);
                    serviceProviderWrapper.ServiceReturned += ServiceProviderWrapper_ServiceReturned;
                    _serviceProvider = serviceProviderWrapper;
                }
                else
                {
                    _serviceProvider = null;
                }
            }
        }

        /// <summary>
        ///     Occurs when service returned.
        /// </summary>
        public event EventHandler<ServiceReturnedEventArgs>? ServiceReturned;

        /// <summary>
        ///     Handles the ServiceReturned event of the ServiceProviderWrapper control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ServiceReturnedEventArgs" /> instance containing the event data.</param>
        private void ServiceProviderWrapper_ServiceReturned(object sender, ServiceReturnedEventArgs e)
        {
            ServiceReturned?.Invoke(this, e);
        }
    }
}