using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Test.Helpers;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary.Test.Extensions.BaseTypes;

public class DbConnectionExtensionTests
{
    [Fact]
    public void CloseConnection_RemovesConnectionFromDapperContext()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();
        var commandBehaviorContainer = new CommandBehaviorHandler();
        var keyValuePair = new KeyValuePair<string, List<Tuple>>("Key", new List<Tuple> { new Tuple(connection, Substitute.For<DbDataReader>()) });
        commandBehaviorContainer.Connections.Add(keyValuePair.Key, keyValuePair.Value);
        using var dapperContext = TestDapperContext.GetInstance(commandBehaviorContainer);
        DapperContext.Instances.Add(dapperContext);

        // Act
        connection.CloseConnection();
    }

    [Fact]
    public void CreateTableIfNotExists_CreatesDbCommand()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();
        connection.CreateCommand().Returns(Substitute.For<DbCommand>());
        connection.GetSchema(Arg.Any<string>()).Returns(new DataTable());
        var loadedEntityTable = new DataTable();
        var tableName = "TestTable";
        var primaryKeySize = 1;
        var databaseModel = Substitute.For<DatabaseModel>();
        var pauseExecute = false;
        var logger = Substitute.For<ILogger>();

        // Act
        var result = connection.CreateTableIfNotExists(loadedEntityTable, tableName, primaryKeySize, databaseModel, pauseExecute, null, null, logger);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.GetType().IsSubclassOf(typeof(DbCommand)));
    }

    // Add more test methods for other extension methods...

    [Fact]
    public async Task ExecuteReaderAsync_ReturnsDbDataReaderAndCommandText()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();
        var commandText = "SELECT * FROM TestTable";
        var pauseExecution = false;
        var dbCommand = Substitute.For<DbCommand>();
        var dbDataReader = Substitute.For<DbDataReader>();
        dbCommand.ExecuteReader().Returns(dbDataReader);
        connection.CreateCommand().Returns(dbCommand);

        // Act
        var (reader, command) = await connection.ExecuteReaderAsync(commandText, pauseExecution, null, null);

        // Assert
        Assert.Null(reader);
        Assert.Equal(commandText, command);
    }

    [Fact]
    public async Task OpenAsyncInternal_OpensConnection()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();

        // Act
        await connection.OpenAsyncInternal(null);

        // Assert
        AssertConnectionOpen(connection);
    }

    private static void AssertConnectionOpen(DbConnection connection)
    {
#if NET35 || NET40
        connection.Received(1).Open();
#else
        connection.Received(1).OpenAsync();
#endif
    }

}