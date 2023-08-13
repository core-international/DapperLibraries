using System.Data.SQLite;
using DapperLibrary.SQLite.DbContexts;
using Xunit;

namespace DapperLibrary.SQLite.Tests;

public class SQLiteClientFactoryTests
{
    [Fact]
    public void Instance_ShouldReturnNonNullSingletonInstance()
    {
        // Act
        var instance = SQLiteClientFactory.Instance;

        // Assert
        Assert.NotNull(instance);
        Assert.IsType<SQLiteClientFactory>(instance);
    }

    [Fact]
    public void CanCreateDataSourceEnumerator_ShouldReturnFalse()
    {
        // Arrange
        var factory = SQLiteClientFactory.Instance;

        // Act
        var canCreateEnumerator = factory.CanCreateDataSourceEnumerator;

        // Assert
        Assert.False(canCreateEnumerator);
    }

    [Fact]
    public void CreateCommand_ShouldReturnSQLiteCommand()
    {
        // Arrange
        var factory = SQLiteClientFactory.Instance;

        // Act
        var command = factory.CreateCommand();

        // Assert
        Assert.NotNull(command);
        Assert.IsType<SQLiteCommand>(command);
    }

    [Fact]
    public void CreateCommandBuilder_ShouldReturnSQLiteCommandBuilder()
    {
        // Arrange
        var factory = SQLiteClientFactory.Instance;

        // Act
        var commandBuilder = factory.CreateCommandBuilder();

        // Assert
        Assert.NotNull(commandBuilder);
        Assert.IsType<SQLiteCommandBuilder>(commandBuilder);
    }

    [Fact]
    public void CreateConnection_ShouldReturnSQLiteConnection()
    {
        // Arrange
        var factory = SQLiteClientFactory.Instance;

        // Act
        var connection = factory.CreateConnection();

        // Assert
        Assert.NotNull(connection);
        Assert.IsType<SQLiteConnection>(connection);
    }

    [Fact]
    public void CreateConnectionStringBuilder_ShouldReturnSQLiteConnectionStringBuilder()
    {
        // Arrange
        var factory = SQLiteClientFactory.Instance;

        // Act
        var connectionStringBuilder = factory.CreateConnectionStringBuilder();

        // Assert
        Assert.NotNull(connectionStringBuilder);
        Assert.IsType<SQLiteConnectionStringBuilder>(connectionStringBuilder);
    }

    [Fact]
    public void CreateDataAdapter_ShouldReturnSQLiteDataAdapter()
    {
        // Arrange
        var factory = SQLiteClientFactory.Instance;

        // Act
        var dataAdapter = factory.CreateDataAdapter();

        // Assert
        Assert.NotNull(dataAdapter);
        Assert.IsType<SQLiteDataAdapter>(dataAdapter);
    }

    [Fact]
    public void CreateParameter_ShouldReturnSQLiteParameter()
    {
        // Arrange
        var factory = SQLiteClientFactory.Instance;

        // Act
        var parameter = factory.CreateParameter();

        // Assert
        Assert.NotNull(parameter);
        Assert.IsType<SQLiteParameter>(parameter);
    }
}