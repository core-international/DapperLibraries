using DependencyInjectionLibrary.Enums;
using DependencyInjectionLibrary.Test.Interfaces;
using DependencyInjectionLibrary.Test.Model;
using Newtonsoft.Json;

#pragma warning disable CS8620
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#if !NETFRAMEWORK
using Microsoft.Extensions.Logging;
#endif

namespace DependencyInjectionLibrary.Test;

[Collection("Non-Parallel Collection")]
public class DependencyInjectionTests
{
    private IServiceProvider _serviceProvider;
    private IServiceProviderContainer _serviceProviderContainer;

    [Fact]
    public void TestDependencyInjection()
    {
        _serviceProvider = typeof(DependencyInjectionTests).ConfigureDependencyInjection(out _serviceProviderContainer,
            new DependencyInjectionItem(LifeCycle.Singleton, typeof(IDependencyInjectionTestModel),
                typeof(DependencyInjectionTestModel)));
#if !NETFRAMEWORK
        var firstLogger = _serviceProvider.GetService(typeof(ILogger<DependencyInjectionTests>));
        var secondLogger = _serviceProvider.GetService(typeof(ILogger<DependencyInjectionTests>));
        var thirdLogger = _serviceProvider.GetService(typeof(ILogger<DependencyInjectionTestModel>));
#endif
        var firstModel = _serviceProvider.GetService(typeof(IDependencyInjectionTestModel));
        var secondModel = _serviceProvider.GetService(typeof(IDependencyInjectionTestModel));
        var value = _serviceProviderContainer.Config["ConnectionStrings"];
        Dictionary<string, string>? s = null;
        if (value != null)
        {
            s = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
        }
#if !NETFRAMEWORK
        Assert.Equal(secondLogger, firstLogger);
        Assert.Equal(thirdLogger, firstLogger);
#endif
        Assert.Equal(secondModel, firstModel);
        if (value != null)
        {
            Assert.False(string.IsNullOrEmpty(s["DefaultConnection"]));
        }
    }
}
