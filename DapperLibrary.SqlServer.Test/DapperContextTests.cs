using System;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.SqlServer.DbContexts;
using DependencyInjectionLibrary.Utility;

namespace DapperLibrary.SqlServer.Test;

public class DapperContextTests
{
    private DependencyInjectionUtility _dependencyInjectionUtility = null!;

    [SetUp]
    public void Setup()
    {
        _dependencyInjectionUtility = new DependencyInjectionUtility();
        _dependencyInjectionUtility.ConfigureDependencyInjection("appsettings.json");
    }

    [Test]
    public void TestDapperContext()
    {
        var dapperContext = new SqlDapperContext(
            _dependencyInjectionUtility.Configuration
        );
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
#if NET45
            dapperContext.ConnectionStringToRead = "DefaultConnection";
            dapperContext.GetScalarWithConnection<DateTime>(dapperContext.ConnectionStringToRead, "select getdate()");
#endif
        Assert.Pass();
    }
}