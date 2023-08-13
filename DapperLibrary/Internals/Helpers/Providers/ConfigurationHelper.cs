using System;

#if NET35 || NET40 || NET45
using DapperLibrary.Configuration;
#endif

#if NET45 || NET461 || NETSTANDARD || NET5_0 || NET6_0 || NET7_0
using Microsoft.Extensions.Configuration;
#endif
using DapperLibrary.Wrappers;

namespace DapperLibrary.Providers;

internal class ConfigurationHelper
{
    private IServiceProvider? _serviceProvider;

    static ConfigurationHelper()
    {
        Instance = new ConfigurationHelper();
    }

    private ConfigurationHelper()
    {
    }

    public IConfiguration Configuration { get; set; } = null!;

    public static ConfigurationHelper Instance { get; }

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