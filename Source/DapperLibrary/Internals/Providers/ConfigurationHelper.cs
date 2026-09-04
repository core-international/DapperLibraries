using System;
using DapperLibrary.Wrappers;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Providers;

internal class ConfigurationHelper
{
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
        get;
        set
        {
            if (field != null)
            {
                var serviceProvider = (ServiceProviderWrapper)field;
                serviceProvider.ServiceReturned -= ServiceProviderWrapper_ServiceReturned;
            }

            if (value != null)
            {
                var serviceProviderWrapper = new ServiceProviderWrapper(value);
                serviceProviderWrapper.ServiceReturned += ServiceProviderWrapper_ServiceReturned;
                field = serviceProviderWrapper;
            }
            else
            {
                field = null;
            }
        }
    }

    public event EventHandler<ServiceReturnedEventArgs>? ServiceReturned;

    private void ServiceProviderWrapper_ServiceReturned(object sender, ServiceReturnedEventArgs e)
    {
        ServiceReturned?.Invoke(this, e);
    }
}