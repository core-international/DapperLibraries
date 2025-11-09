using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using DapperLibrary.SQLite.DbContexts;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Xunit;
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.SQLite.Tests;

public class SQLiteDapperContextTests
{
    [Fact]
    public void Use_ShouldReturnContextCreator()
    {
        // Arrange
        var contextCreator = new ContextCreator();

        // Act
        var result = SQLiteDapperContext.Use();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ContextCreator>(result);
    }

    [Fact]
    public void Use_WithContextCreator_ShouldInvokeCreateContext()
    {
        // Arrange
        var contextCreator = Substitute.For<ContextCreator>();

        // Act
        var result = SQLiteDapperContext.Use(contextCreator);

        // Assert
        Assert.NotNull(result.CreateContext);
        contextCreator.Received().CreateContext(Arg.Any<DapperConnectionStringSettings>());
    }

    [Fact]
    public void Use_WithConnectionStringAndProviderName_ShouldReturnContextCreator()
    {
        // Arrange
        var connectionString = "Data Source=test.db";
        var providerName = "System.Data.SQLite";

        // Act
        var result = SQLiteDapperContext.Use(connectionString, providerName);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ContextCreator>(result);
    }

    [Fact]
    public void UseOnce_ShouldReturnContextCreatorAndSubscribeToContextCreated()
    {
        // Arrange
        var contextCreator = Substitute.For<ContextCreator>();

        // Act
        var result = SQLiteDapperContext.UseOnce();

        // Assert
        Assert.NotNull(result);
        contextCreator.Received().ContextCreated += Arg.Any<EventHandler<ValueEventArgs<IDapperContext>>>();
    }

    [Fact]
    public void Constructor_WithNoParams_ShouldInitializeWithDefaultConnectionString()
    {
        // Arrange

        // Act
        var context = new SQLiteDapperContext();

        // Assert
        Assert.NotNull(context);
        // Additional assertions can be made depending on the internal behavior of the constructor
    }

    [Fact]
    public void Constructor_WithConnectionStringSettings_ShouldInitialize()
    {
        // Arrange
        var connectionStringSettings = new DapperConnectionStringSettings("TestConnection", "Data Source=test.db", "System.Data.SQLite");

        // Act
        var context = new SQLiteDapperContext(connectionStringSettings);

        // Assert
        Assert.NotNull(context);
        // Additional assertions can be made depending on the internal behavior of the constructor
    }

    [Fact]
    public void Constructor_WithConfiguration_ShouldInitialize()
    {
        // Arrange
        var configuration = Substitute.For<IConfiguration>();

        // Act
        var context = new SQLiteDapperContext(configuration);

        // Assert
        Assert.NotNull(context);
        // Additional assertions can be made depending on the internal behavior of the constructor
    }

    // Test for Use(ContextCreator)
    [Fact]
    public void Use_WithNullConnection_ShouldReturnNullDapperContext()
    {
        // Arrange
        var contextCreator = new ContextCreator();

        // Act
        var result = SQLiteDapperContext.Use(contextCreator);

        // Assert
        var dapperContext = result.CreateContext?.Invoke(null!);
        Assert.Null(dapperContext);
    }

    // Test for EnsureConnection method
    [Fact]
    public void EnsureConnection_WithMismatchedProviderName_ShouldReturnNull()
    {
        // Arrange
        var connectionStringSettings = new DapperConnectionStringSettings("TestConnection", "Data Source=test.db", "System.Data.SqlClient");

        // Act
        var result = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connectionStringSettings, ".SQLite");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void EnsureConnection_WithMatchedProviderName_ShouldReturnConnectionStringSettings()
    {
        // Arrange
        var connectionStringSettings = new DapperConnectionStringSettings("TestConnection", "Data Source=test.db", "System.Data.SQLite");

        // Act
        var result = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connectionStringSettings, ".SQLite");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(connectionStringSettings, result);
    }

    // Test for EnsureContextCreator with parameters
    [Fact]
    public void EnsureContextCreator_WithValidParams_ShouldReturnContextCreator()
    {
        // Arrange
        var connectionString = "Data Source=test.db";
        var providerName = "System.Data.SQLite";

        // Act
        var result = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(connectionString, providerName, settings => new SQLiteDapperContext(settings));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ContextCreator>(result);
    }

    // Test for Dispose event in DisposedHandler class
    [Fact]
    public void DisposedHelper_ShouldDisposeContextCreator()
    {
        // Arrange
        var contextCreator = Substitute.For<ContextCreator>();
        var dapperContext = Substitute.For<IDapperContext>();

        // Act
        dapperContext.Disposed += Raise.Event<EventHandler>();

        // Assert
        contextCreator.Received().Dispose();
    }

}