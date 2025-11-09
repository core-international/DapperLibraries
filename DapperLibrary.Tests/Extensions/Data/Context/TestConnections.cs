using System.Data;
using System.Security.Principal;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class TestConnections
{
    [Fact]
    public void ConnectionsTest()
    {
        // Arrange
        var sqlSelect =
            $"select count(1) FROM sys.sysprocesses WHERE dbid > 0 and loginame='{WindowsIdentity.GetCurrent().Name}'";
        
        // Act
        var firstDatabase = MockedSqlDapperContext.GetInstance();
        var firstDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secontDatabase = MockedSqlDapperContext.GetInstance();
        var secondDataReader = secontDatabase.Operations.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        secontDatabase.Dispose();
        firstDataReader.Close();
        firstDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var rowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();

        // Assert
        Assert.True(firstRowCount <= secondRowCount);
        Assert.True(firstRowCount >= rowCount);
    }

    [Fact]
    public void OtherConnectionsTest()
    {
        // Arrange
        var sqlSelect =
            $"select count(1) FROM sys.sysprocesses WHERE dbid > 0 and loginame='{WindowsIdentity.GetCurrent().Name}'";
        
        // Act
        var firstDatabase =
            MockedSqlDapperContext.GetInstance();
        var firstDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secondDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();
        var rowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();

        // Assert
        Assert.True(firstRowCount < secondRowCount);
        Assert.True(rowCount == 0);
    }

    [Fact]
    public void TestCloseConnectionByDataReader()
    {
        // Arrange
        var sqlSelect =
            $"select count(1) FROM sys.sysprocesses WHERE dbid > 0 and loginame='{WindowsIdentity.GetCurrent().Name}'";
        
        // Act
        var firstDatabase =
            MockedSqlDapperContext.GetInstance();
        var firstDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secondDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.CloseConnectionAssociatedWithDataReader(firstDataReader);
        var rowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();

        // Assert
        Assert.True(firstRowCount <= secondRowCount);
        Assert.True(rowCount == 1);
    }

    [Fact]
    public void ThirdConnectionsTest()
    {
        // Arrange
        var sqlSelect =
            $"select count(1) FROM sys.sysprocesses WHERE dbid > 0 and loginame='{WindowsIdentity.GetCurrent().Name}'";
        
        // Act
        var firstDatabase = MockedSqlDapperContext.GetInstance();
        var firstDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secondDataReader = firstDatabase.Operations.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();
        var rowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();

        // Assert
        Assert.True(firstRowCount < secondRowCount);
        Assert.True(rowCount == 0);
    }
}