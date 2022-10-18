using System;
using System.Data;
using System.Linq;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Internals;
using DapperLibrary.Model;
using DapperLibrary.SqlServer.DbContexts;
using DependencyInjectionLibrary.Utility;
using static NUnit.Framework.Assert;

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
    public void WhenGetScalarIsCalled_ThenSucceeds()
    {
        var dapperContext = new SqlDapperContext(
            _dependencyInjectionUtility.Configuration
        );
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
#if NET45
            dapperContext.ConnectionStringToRead = "DefaultConnection";
            dapperContext.GetScalarWithConnection<DateTime>(dapperContext.ConnectionStringToRead, "select getdate()");
#endif
        Pass();
    }

    [Test]
    public void WhenGetScalarIsCalled2Times_ThenSucceeds()
    {
        var dapperContext = new SqlDapperContext(
            _dependencyInjectionUtility.Configuration
        );
        dapperContext.CloseConnectionOnDispose();
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault().Count;
        dapperContext.Dispose();
        AreEqual(1, connectionsCount);
        AreEqual(0, dapperContext.Connections.Count);
    }

    [Test]
    public void WhenCloseConnectionOnDispose_DoubleGetDataReaderWorks()
    {
        var dapperContext = new SqlDapperContext(
            _dependencyInjectionUtility.Configuration
        );
        dapperContext.CloseConnectionOnDispose();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()");
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()");
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault().Count;
        dapperContext.Dispose();
        AreEqual(2, connectionsCount);
        AreEqual(0, dapperContext.Connections.Count);
    }

    [Test]
    public void TestDoubleGetDataReaderContext()
    {
        var dapperContext = new SqlDapperContext(
            _dependencyInjectionUtility.Configuration
        );
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()").Dispose();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()").Dispose();
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault().Count;
        AreEqual(1, connectionsCount);
        AreEqual(0, dapperContext.Connections.Values.FirstOrDefault().Count(y=>y.Item1.State==ConnectionState.Open));
    }
}