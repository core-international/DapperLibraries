using System.Data;
using System.Data.Common;
using DapperLibrary.Data.Context;
using DapperLibrary.Tasks;
using DapperLibrary.Test.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class LoadDataTableFromNameExtensionTests
{
    [Fact]
    public void LoadDataTableFromNameWithConnection_ReturnsDataTableAndCommand()
    {
        // Arrange
        var context = TestDapperContext.GetMockedDapperContext();
        var dapperTask = new Runner(context);
        context.Runner.Returns(dapperTask);
        var connectionStringName = "TestConnection";
        var tableName = "TestTable";
        var where = "ID = @id";
        var values = new object?[] { new { id = 1 } };
        var expected = $"select * from [{tableName}] where {where}";

        // Act
        var (dataTable, command) = context.LoadDataTableFromNameWithConnection(connectionStringName, tableName, where, values);

        // Assert
        Assert.NotNull(dataTable);
        Assert.IsType<DataTable>(dataTable);
        Assert.NotNull(command);
        Assert.Equal(expected, command);
    }

    [Fact]
    public async Task LoadDataTableFromNameWithConnectionAsync_ReturnsDataTableAndCommand()
    {
        // Arrange
        var context = TestDapperContext.GetMockedDapperContext();
        var connectionStringName = "TestConnection";
        var tableName = "TestTable";
        var where = "ID = @id";
        var values = new object?[] { new { id = 1 } };
        var dbConnection = Substitute.For<DbConnection>();
        var dbCommand = Substitute.For<DbCommand>();
        dbCommand.CommandText.Returns(string.Empty);
        dbConnection.CreateCommand().Returns(dbCommand);
        var dataReader = Substitute.For<DbDataReader>();
        var executeReaderAsyncResult = (dataReader, $"SELECT * FROM {tableName} WHERE {where}");
        MockExecuteReader(dbCommand, dataReader);
        context.CreateConnection(Arg.Any<string>()).Returns(dbConnection);
        var expected = $"select * from [{tableName}] where {where}";

        // Act
        var (dataTable, command) = await context.LoadDataTableFromNameWithConnectionAsync(connectionStringName, tableName, where, values);

        // Assert
        Assert.NotNull(dataTable);
        Assert.IsType<DataTable>(dataTable);
        Assert.NotNull(command);
        Assert.Equal(expected, command);
    }

    [Fact]
    public void LoadDataTableFromName_ReturnsDataTableAndCommand()
    {
        // Arrange
        var context = TestDapperContext.GetMockedDapperContext();
        var dapperTask = new Runner(context);
        context.Runner.Returns(dapperTask);
        var tableName = "TestTable";
        var where = "ID = @id";
        var values = new object?[] { new { id = 1 } };
        var expected = $"select * from [{tableName}] where {where}";

        // Act
        var (dataTable, command) = context.LoadDataTableFromName(tableName, where: where, values: values);

        // Assert
        Assert.NotNull(dataTable);
        Assert.IsType<DataTable>(dataTable);
        Assert.NotNull(command);
        Assert.Equal(expected, command);
    }

    [Fact]
    public async Task LoadDataTableFromNameAsync_ReturnsDataTableAndCommand()
    {
        // Arrange
        var context = TestDapperContext.GetMockedDapperContext();
        var tableName = "TestTable";
        var where = "ID = @id";
        var values = new object?[] { new { id = 1 } };
        var connectionString = "TestConnection";
        context.ConnectionStringToRead.Returns(connectionString);
        var dbConnection = Substitute.For<DbConnection>();
        var dbCommand = Substitute.For<DbCommand>();
        dbConnection.CreateCommand().Returns(dbCommand);
        var dataReader = Substitute.For<DbDataReader>();
        var expected = $"select * from [{tableName}] where {where}";
        MockExecuteReader(dbCommand, dataReader);
        context.CreateConnection(Arg.Any<string>()).Returns(dbConnection);

        // Act
        var (dataTable, command) = await context.LoadDataTableFromNameAsync(tableName, where: where, values: values);

        // Assert
        Assert.NotNull(dataTable);
        Assert.IsType<DataTable>(dataTable);
        Assert.NotNull(command);
        Assert.Equal(expected, command);
    }

    private static void MockExecuteReader(DbCommand dbCommand, IDataReader dataReader)
    {
        dbCommand.ExecuteReader().Returns(dataReader);
    }
}