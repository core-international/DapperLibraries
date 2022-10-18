using System;
using DapperLibrary.Model;

namespace DapperLibrary.Internals;

/// <summary>
///     Class ServiceProviderWrapper.
///     Implements the <see cref="IServiceProvider" />
/// </summary>
/// <seealso cref="IServiceProvider" />
internal class ServiceProviderWrapper : IServiceProvider
{
    /// <summary>
    ///     The inner provider
    /// </summary>
    private readonly IServiceProvider _innerProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ServiceProviderWrapper" /> class.
    /// </summary>
    /// <param name="innerProvider">The inner provider.</param>
    public ServiceProviderWrapper(IServiceProvider innerProvider)
    {
        _innerProvider = innerProvider;
    }

    /// <summary>
    ///     Gets the service.
    /// </summary>
    /// <param name="serviceType">Type of the service.</param>
    /// <returns>System.Object.</returns>
    public object GetService(Type serviceType)
    {
        var service = _innerProvider.GetService(serviceType);
        ServiceReturned?.Invoke(this, new ServiceReturnedEventArgs(service));
        return service;
    }

    /// <summary>
    ///     Occurs when service returned.
    /// </summary>
    public event EventHandler<ServiceReturnedEventArgs> ServiceReturned = null!;
}