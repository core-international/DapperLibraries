using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class DumpCommandTests
{
    [Fact]
    public void TestDumpCommand()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.DumpCommand = true;
        string commandText = string.Empty;
        dapperContext.CommandDumped += (_, e) =>
        {
            commandText = e.CommandText;
        };
        var dateTime = DateTime.Now;

        // Act
        dapperContext.GetDataTable("select {0},{1}, {2}", "Test", dateTime, 4);
        
        // Assert
        Assert.Equal($"select 'Test','{dateTime.ToIso8601()}', 4", commandText);
    }
}