using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data;
#if !NET45
using DependencyInjectionLibrary.Utility;
#endif
namespace DappeerLibrary.SqlServer.Test
{
    public class DapperContextTests
    {
#if !NET45
        private DependencyInjectionUtility _dependencyInjectionUtility = null!;

        [SetUp]
        public void Setup()
        {
            _dependencyInjectionUtility = new DependencyInjectionUtility();
            _dependencyInjectionUtility.ConfigureDependencyInjection("appsettings.json");
        }
#endif

        [Test]
        public void TestDapperContext()
        {
            var dapperContext = new DapperContext(
#if !NET45               
                _dependencyInjectionUtility.Configuration, 
#endif
                new SqlProviderFactory());
            var dateTime = dapperContext.GetScalar<DateTime>("DefaultConnection", "select getdate()");
            Assert.Pass();
        }
    }
}