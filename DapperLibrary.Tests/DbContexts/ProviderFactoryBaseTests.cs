#pragma warning disable CS8622
using System.Data.Common;
using DapperLibrary.Tests.Internals;
using NSubstitute;
using Xunit;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;

namespace DapperLibrary.Tests.DbContexts;

public class ProviderFactoryBaseTests
{
    [Fact]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();

        // Act
        var factory = new TestProviderFactory(clientFactory);

        // Assert
        Assert.NotNull(factory.ClientFactory);
        Assert.NotNull(factory.ParameterModel);
        Assert.NotNull(factory.DatabaseModel);
        Assert.Equal(clientFactory, factory.ClientFactory);
    }

    [Fact]
    public void CreateParameter_ShouldCallClientFactoryCreateParameter()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var dbParameter = Substitute.For<DbParameter>();
        clientFactory.CreateParameter().Returns(dbParameter);
        var factory = new TestProviderFactory(clientFactory);

        // Act
        var parameter = factory.CreateParameter();

        // Assert
        Assert.Equal(dbParameter, parameter);
        clientFactory.Received(1).CreateParameter();
    }

    [Fact]
    public void CreateDataAdapter_ShouldReturnDbDataAdapterFromClientFactory()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var dataAdapter = Substitute.For<DbDataAdapter>();
        clientFactory.CreateDataAdapter().Returns(dataAdapter);
        var factory = new TestProviderFactory(clientFactory);

        // Act
        var result = factory.CreateDataAdapter();

        // Assert
        Assert.Equal(dataAdapter, result);
        clientFactory.Received(1).CreateDataAdapter();
    }

    [Fact]
    public void CreateCommandBuilder_ShouldReturnDbCommandBuilderFromClientFactory()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var commandBuilder = Substitute.For<DbCommandBuilder>();
        clientFactory.CreateCommandBuilder().Returns(commandBuilder);
        var factory = new TestProviderFactory(clientFactory);

        // Act
        var result = factory.CreateCommandBuilder();

        // Assert
        Assert.Equal(commandBuilder, result);
        clientFactory.Received(1).CreateCommandBuilder();
    }

    [Fact]
    public void CreateConnection_ShouldReturnDbConnectionFromClientFactory()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var connection = Substitute.For<DbConnection>();
        clientFactory.CreateConnection().Returns(connection);
        var factory = new TestProviderFactory(clientFactory);

        // Act
        var result = factory.CreateConnection();

        // Assert
        Assert.Equal(connection, result);
        clientFactory.Received(1).CreateConnection();
    }

    [Fact]
    public void RowUpdatedEvent_ShouldAddAndRemoveEventHandlersCorrectly()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var factory = new TestProviderFactory(clientFactory);
        EventHandler<RowUpdatedEventArgs> handler = (_, _) => { };

        // Act
        factory.RowUpdated += handler;
        factory.RowUpdated -= handler;

        // Assert
        Assert.Empty(factory._delegates);
    }

    [Fact]
    public void RowUpdatingEvent_ShouldAddAndRemoveEventHandlersCorrectly()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var factory = new TestProviderFactory(clientFactory);
        EventHandler<RowUpdatingEventArgs> handler = (_, _) => { };

        // Act
        factory.RowUpdating += handler;
        factory.RowUpdating -= handler;

        // Assert
        Assert.Empty(factory._updatingDelegates);
    }

    [Fact]
    public void RemoveAllEvents_ShouldClearAllEventHandlers()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var factory = new TestProviderFactory(clientFactory);

        void UpdatedHandler(object o, RowUpdatedEventArgs rowUpdatedEventArgs)
        {
        }

        void UpdatingHandler(object o, RowUpdatingEventArgs rowUpdatingEventArgs)
        {
        }

        factory.RowUpdated += UpdatedHandler;
        factory.RowUpdating += UpdatingHandler;

        // Act
        factory.RemoveAllEvents();

        // Assert
        Assert.Empty(factory._updatingDelegates);
        Assert.Empty(factory._delegates);
    }

    [Fact]
    public void PrepareCommandParameters_ShouldFormatCommandTextAndSetupParameters()
    {
        // Arrange
        var clientFactory = Substitute.For<DbProviderFactory>();
        var factory = new TestProviderFactory(clientFactory);
        var dbCommand = new SqlCommand();
        var commandText = "SELECT * FROM Users WHERE Id = {0}";
        var values = new object[] { 1 };

        // Act
        var result = factory.PrepareCommandParameters(new TestDatabaseModel
        {
            DumpedCommand = null!,
            BeginDelimiter = null!,
            EndDelimiter = null!,
            EndOfStatement = null!,
            ParameterName = null!,
            Max = null!,
        }, dbCommand, commandText, values);

        // Assert
        Assert.Equal("SELECT * FROM Users WHERE Id = @Par0", result);
        Assert.Equal("@Par0", dbCommand.Parameters[0].ParameterName);
        Assert.Equal(1, dbCommand.Parameters[0].Value);
    }
}