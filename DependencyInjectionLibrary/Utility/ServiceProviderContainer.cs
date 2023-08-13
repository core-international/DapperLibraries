namespace DependencyInjectionLibrary;

public class ServiceProviderContainer
{
    private ServiceProviderContainer()
    {
    }

    public static IServiceProviderContainer Instance { get; set; } = new ServiceProviderContainerInternal();
}