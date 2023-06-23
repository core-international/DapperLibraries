using System;
using System.Data;
using System.Linq;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using NUnit.Framework;
using static NUnit.Framework.Assert;

namespace DapperLibrary.SqlServer.Test;

public class DapperContextTests
{
    [Test]
    public void TestDoubleGetDataReaderContext()
    {
        var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()")!.Dispose();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()")!.Dispose();
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault()?.Count ?? 0;
        That(connectionsCount, Is.EqualTo(1));
        That(dapperContext.Connections.Values.FirstOrDefault()?.Count(y => y.Item1.State == ConnectionState.Open) ?? 0, Is.EqualTo(0));
    }

    [Test]
    public void WhenCloseConnectionOnDispose_DoubleGetDataReaderWorks()
    {
        var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.CloseConnectionWhenDataReaderCloses();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()");
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()");
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault()?.Count ?? 0;
        dapperContext.Dispose();
        That(connectionsCount, Is.EqualTo(2));
        That(dapperContext.Connections.Count, Is.EqualTo(0));
    }

    [Test]
    public void WhenGetScalarIsCalled_ThenSucceeds()
    {
        var dapperContext = MockedSqlDapperContext.GetInstance();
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
        var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.CloseConnectionWhenDataReaderCloses();
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault()?.Count ?? 0;
        dapperContext.Dispose();
        That(connectionsCount, Is.EqualTo(1));
        That(dapperContext.Connections.Count, Is.EqualTo(0));
    }
}