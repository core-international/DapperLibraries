using System;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Model;
#if NET45 || NET461 || NETSTANDARD || NET5_0 || NET6_0 || NET7_0
using Microsoft.Extensions.Configuration;
#endif

namespace DapperLibrary.Providers
{
    public class ConfigurationHolder
    {
        private IServiceProvider? _serviceProvider;

        static ConfigurationHolder()
        {
            Instance = new ConfigurationHolder();
        }

        private ConfigurationHolder()
        {
        }

        public IConfiguration Configuration { get; set; } = null!;

        public static ConfigurationHolder Instance { get; }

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

        public event EventHandler<ServiceReturnedEventArgs>? ServiceReturned;

        private void ServiceProviderWrapper_ServiceReturned(object sender, ServiceReturnedEventArgs e)
        {
            ServiceReturned?.Invoke(this, e);
        }
    }
}