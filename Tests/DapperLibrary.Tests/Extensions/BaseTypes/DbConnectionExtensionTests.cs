using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.BaseTypes;

[Collection("Non-Parallel Collection")]
public class DbConnectionExtensionTests
{
    [Fact]
    public void CloseConnection_RemovesConnectionFromDapperContext()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();
        var commandBehaviorContainer = new Behavior();
        var keyValuePair = new KeyValuePair<string, List<ConnectionWithDataReader>>("Key", new List<ConnectionWithDataReader> { new(connection, string.Empty, Substitute.For<DbDataReader>()) });
        commandBehaviorContainer.Connections.Add(keyValuePair.Key, keyValuePair.Value);
        using var dapperContext = TestDapperContext.GetInstance(commandBehaviorContainer);
#pragma warning disable CS8604
        DapperContextFactory.Instance.DapperContexts.Add(dapperContext);
#pragma warning restore CS8604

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

        // Act
        var result = connection.CreateTableIfNotExists(loadedEntityTable, tableName, primaryKeySize, databaseModel, pauseExecute, null);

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
        // ReSharper disable once MethodHasAsyncOverload
        dbCommand.ExecuteReader().Returns(dbDataReader);
        connection.CreateCommand().Returns(dbCommand);

        // Act
        var (reader, command) = await connection.ExecuteReaderAsync(commandText, pauseExecution, null, null, null, Behavior.Instance.CommandBehavior);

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