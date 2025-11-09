using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class DapperContextTests
{
    [Fact]
    public void TestDoubleGetDataReaderContext()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        ((DapperContext)context!).ConnectionOperations.GetDataReader("DefaultConnection", "select getdate()")!.Dispose();
        ((DapperContext)context).ConnectionOperations.GetDataReader("DefaultConnection", "select getdate()")!.Dispose();
        var connectionsCount = ((DapperContext)context).Connections.Values.FirstOrDefault()?.Count ?? 0;
        Assert.True(connectionsCount == 1);
        Assert.True((((DapperContext)context).Connections.Values.FirstOrDefault()?.Count(y => y.Connection.State == ConnectionState.Open) ?? 0) == 0);
    }

    [Fact]
    public void WhenCloseConnectionOnDispose_DoubleGetDataReaderWorks()
    {
        var context = MockedSqlDapperContext.GetInstance();
        context.CloseConnection = CloseConnection.WhenDataReaderCloses;
        ((DapperContext)context).ConnectionOperations.GetDataReader("DefaultConnection", "select getdate()");
        ((DapperContext)context).ConnectionOperations.GetDataReader("DefaultConnection", "select getdate()");
        var connectionsCount = ((DapperContext)context).Connections.Values.FirstOrDefault()?.Count ?? 0;
        context.Dispose();
        Assert.True(connectionsCount == 2);
        Assert.True(((DapperContext)context).Connections.Count == 0);
    }

    [Fact]
    public void WhenGetScalarIsCalled_ThenSucceeds()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        ((DapperContext)context!).ConnectionOperations.GetScalar<DateTime>("DefaultConnection", "select getdate()");
#if NET45
            context.ConnectionStringToRead = "DefaultConnection";
            context.GetScalarWithConnection<DateTime>(dapperContext.ConnectionStringToRead, "select getdate()");
#endif
    }

    [Fact]
    public void WhenGetScalarIsCalled2Times_ThenSucceeds()
    {
        var context = MockedSqlDapperContext.GetInstance();
        context.CloseConnection = CloseConnection.WhenDataReaderCloses;
        ((DapperContext)context).ConnectionOperations.GetScalar<DateTime>("DefaultConnection", "select getdate()");
        ((DapperContext)context).ConnectionOperations.GetScalar<DateTime>("DefaultConnection", "select getdate()");
        var connectionsCount = ((DapperContext)context).Connections.Values.FirstOrDefault()?.Count ?? 0;
        context.Dispose();
        Assert.True(connectionsCount == 1);
        Assert.True(((DapperContext)context).Connections.Count == 0);
    }
}