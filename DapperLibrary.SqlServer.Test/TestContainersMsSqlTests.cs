using System.IO;
using System.Reflection;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class TestContainersMsSqlTests
{
    [Fact]
    public void TestRestoreDatabase()
    {
        // Prepare
        var databaseToRestorePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, Path.Combine("Resources", "Northwind.bak"));
        var context = MockedSqlDapperContext.UseTestContainerMsSql(databaseToRestorePath);

        // Act
        var n = context.GetScalar<int>("select count(1) from Orders");

        // Assert
        Assert.True(n > 0);
    }

}