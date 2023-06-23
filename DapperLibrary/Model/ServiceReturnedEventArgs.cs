using System;

namespace DapperLibrary.Model;

public class ServiceReturnedEventArgs : EventArgs
{
    public ServiceReturnedEventArgs(object serviceCreated)
    {
        ServiceCreated = serviceCreated;
    }

    public object ServiceCreated { get; }
}