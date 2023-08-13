using System.Data;
using System.Security.Principal;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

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
        var firstDataReader = firstDatabase.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secontDatabase = MockedSqlDapperContext.GetInstance();
        var secondDataReader = secontDatabase.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        secontDatabase.Dispose();
        firstDataReader.Close();
        firstDataReader = firstDatabase.GetDataReader(sqlSelect);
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
        var firstDataReader = firstDatabase.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secondDataReader = firstDatabase.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();
        int rowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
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
        var firstDataReader = firstDatabase.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secondDataReader = firstDatabase.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.CloseConnectionAssociatedWithDataReader(firstDataReader);
        int rowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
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
        var firstDataReader = firstDatabase.GetDataReader(sqlSelect);
        firstDataReader!.Read();
        var firstRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        var secondDataReader = firstDatabase.GetDataReader(sqlSelect);
        secondDataReader!.Read();
        var secondRowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();
        int rowCount = firstDatabase.AllocatedConnections.Count(c => c.State != ConnectionState.Closed);
        firstDatabase.Dispose();

        // Assert
        Assert.True(firstRowCount < secondRowCount);
        Assert.True(rowCount == 0);
    }
}