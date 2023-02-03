using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Interfaces;
using DependencyInjectionLibrary.Model;
using DependencyInjectionLibrary.Model.Enums;
using DependencyInjectionLibrary.Test.Interfaces;
using DependencyInjectionLibrary.Test.Model;
using Newtonsoft.Json;
using Xunit;
#if !NETFRAMEWORK
using Microsoft.Extensions.Logging;
#endif

namespace DependencyInjectionLibrary.Test;

public class DependencyInjectionTests
{
    private IServiceProvider _serviceProvider = null!;
    private IServiceProviderContainer _serviceProviderContainer = null!;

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