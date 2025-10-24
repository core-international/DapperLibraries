using System;
using System.Data;
using System.Linq;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class DapperContextTests
{
    [Fact]
    public void TestDoubleGetDataReaderContext()
    {
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()")!.Dispose();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()")!.Dispose();
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault()?.Count ?? 0;
        Assert.True(connectionsCount == (1));
        Assert.True((dapperContext.Connections.Values.FirstOrDefault()?.Count(y => y.Item1.State == ConnectionState.Open) ?? 0) == (0));
    }

    [Fact]
    public void WhenCloseConnectionOnDispose_DoubleGetDataReaderWorks()
    {
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.CloseConnectionWhenDataReaderCloses();
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()");
        dapperContext.GetDataReaderWithConnection("DefaultConnection", "select getdate()");
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault()?.Count ?? 0;
        dapperContext.Dispose();
        Assert.True(connectionsCount == (2));
        Assert.True(dapperContext.Connections.Count == (0));
    }

    [Fact]
    public void WhenGetScalarIsCalled_ThenSucceeds()
    {
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
#if NET45
            dapperContext.ConnectionStringToRead = "DefaultConnection";
            dapperContext.GetScalarWithConnection<DateTime>(dapperContext.ConnectionStringToRead, "select getdate()");
#endif
    }

    [Fact]
    public void WhenGetScalarIsCalled2Times_ThenSucceeds()
    {
        var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.CloseConnectionWhenDataReaderCloses();
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
        dapperContext.GetScalarWithConnection<DateTime>("DefaultConnection", "select getdate()");
        var connectionsCount = dapperContext.Connections.Values.FirstOrDefault()?.Count ?? 0;
        dapperContext.Dispose();
        Assert.True(connectionsCount == (1));
        Assert.True(dapperContext.Connections.Count == (0));
    }
}