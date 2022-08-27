using DependencyInjectionLibrary.Extensions;
using DependencyInjectionLibrary.Model;
using DependencyInjectionLibrary.Test.Interfaces;
using DependencyInjectionLibrary.Test.Model;
using Microsoft.Extensions.Logging;
using LifeCycle = DependencyInjectionLibrary.Model.Enums.LifeCycle;

namespace DependencyInjectionLibrary.Test
{
    public class Tests
    {
        private IServiceProvider _serviceProvider = null!;

        [SetUp]
        public void Setup()
        {
            _serviceProvider = typeof(Tests).ConfigureDependencyInjection(
                new DependencyInjectionItem(LifeCycle.Transient, typeof(IDependencyInjectionTestModel),
                    typeof(DependencyInjectionTestModel)));
        }

        [Test]
        public void TestDependencyInjection()
        {
            var firstLogger = _serviceProvider.GetService(typeof(ILogger<Tests>));
            var secondLogger = _serviceProvider.GetService(typeof(ILogger<Tests>));
            var thirdLogger = _serviceProvider.GetService(typeof(ILogger<DependencyInjectionTestModel>));
            var firstModel = _serviceProvider.GetService(typeof(IDependencyInjectionTestModel));
            var secondModel = _serviceProvider.GetService(typeof(IDependencyInjectionTestModel));
            Assert.That(secondLogger, Is.EqualTo(firstLogger));
            Assert.That(thirdLogger, Is.EqualTo(firstLogger));
            Assert.That(secondModel, Is.Not.EqualTo(firstModel));
        }
    }
}