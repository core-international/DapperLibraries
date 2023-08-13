namespace DapperLibrary.Test.Internals;

// Mock class to simulate a service provider
public class TestServiceProvider : IServiceProvider
{
    public event EventHandler<ServiceReturnedEventArgs>? ServiceReturned;

    public void RaiseServiceReturnedEvent()
    {
            ServiceReturned?.Invoke(this, new ServiceReturnedEventArgs(""));
        }

    public object GetService(Type serviceType)
    {
            throw new NotImplementedException();
        }
}