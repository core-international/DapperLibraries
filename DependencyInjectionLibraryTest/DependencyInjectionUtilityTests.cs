using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Interfaces;
using DependencyInjectionLibrary.Model;
using DependencyInjectionLibrary.Test.Interfaces;
using DependencyInjectionLibrary.Test.Model;
using Newtonsoft.Json;
#if !NETFRAMEWORK
using Microsoft.Extensions.Logging;
#endif
using LifeCycle = DependencyInjectionLibrary.Model.Enums.LifeCycle;

namespace DependencyInjectionLibrary.Test;

public class DependencyInjectionTests
{
    private IServiceProvider _serviceProvider = null!;
    private IServiceProviderContainer _serviceProviderContainer = null!;

    [SetUp]
    public void Setup()
    {
        _serviceProvider = typeof(DependencyInjectionTests).ConfigureDependencyInjection(out _serviceProviderContainer,
            new DependencyInjectionItem(LifeCycle.Transient, typeof(IDependencyInjectionTestModel),
                typeof(DependencyInjectionTestModel)));
    }

    [Test]
    public void TestDependencyInjection()
    {
#if !NETFRAMEWORK
        var firstLogger = _serviceProvider.GetService(typeof(ILogger<Tests>));
        var secondLogger = _serviceProvider.GetService(typeof(ILogger<Tests>));
        var thirdLogger = _serviceProvider.GetService(typeof(ILogger<DependencyInjectionTestModel>));
#endif
        var firstModel = _serviceProvider.GetService(typeof(IDependencyInjectionTestModel));
        var secondModel = _serviceProvider.GetService(typeof(IDependencyInjectionTestModel));
        var value = _serviceProviderContainer.Config["ConnectionStrings"];
        var s = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
#if !NETFRAMEWORK
        Assert.That(secondLogger, Is.EqualTo(firstLogger));
        Assert.That(thirdLogger, Is.EqualTo(firstLogger));
#endif
        Assert.That(secondModel, Is.Not.EqualTo(firstModel));
        Assert.IsFalse(string.IsNullOrEmpty(s["DefaultConnection"]));
    }
}