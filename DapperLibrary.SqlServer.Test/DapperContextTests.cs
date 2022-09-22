using System;
using DapperLibrary.Extensions.Data;
using DapperLibrary.SqlServer.DbContexts;
#if !NET45
using DependencyInjectionLibrary.Utility;
#endif
namespace DapperLibrary.SqlServer.Test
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
            var dapperContext = new SqlDapperContext(
#if !NET45               
                _dependencyInjectionUtility.Configuration
#endif
            );
            dapperContext.GetScalar<DateTime>("DefaultConnection", "select getdate()");
#if NET45
            dapperContext.ConnectionStringToRead = "DefaultConnection";
            dapperContext.GetScalar<DateTime>("select getdate()");
#endif
            Assert.Pass();
        }
    }
}