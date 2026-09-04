using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class DumpCommandTests
{
    [Fact]
    public void TestDumpCommand()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.DatabaseModel.DumpCommand = true;
        var commandText = string.Empty;
        dapperContext.CommandDumped += (_, e) =>
        {
            commandText = e.CommandText;
        };
        var dateTime = DateTime.Now;

        // Act
        dapperContext.Operations.GetDataTable("select {0},{1}, {2}", "Test", dateTime, 4);
        
        // Assert
        Assert.Equal($"select 'Test','{dateTime.ToIso8601()}', 4", commandText);
    }
}