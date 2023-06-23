using System;
using DapperLibrary.Model;

namespace DapperLibrary.Internals;

internal class ServiceProviderWrapper : IServiceProvider
{
    private readonly IServiceProvider _innerProvider;

    public ServiceProviderWrapper(IServiceProvider innerProvider)
    {
        _innerProvider = innerProvider;
    }

    public object GetService(Type serviceType)
    {
        var service = _innerProvider.GetService(serviceType);
        ServiceReturned.Invoke(this, new ServiceReturnedEventArgs(service));
        return service;
    }

    public event EventHandler<ServiceReturnedEventArgs> ServiceReturned = null!;
}