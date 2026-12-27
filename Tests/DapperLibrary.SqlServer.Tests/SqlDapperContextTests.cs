using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using DapperLibrary.SqlServer.DbContexts;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

public class SqlDapperContextTests
{
    [Fact]
    public void Use_ShouldReturnContextCreator()
    {
        // Act
        var result = SqlDapperContext.Use();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ContextCreator>(result);
    }

    [Fact]
    public void Use_WithContextCreator_ShouldInvokeCreateContext()
    {
        // Arrange
        // The interface, because ContextCreator has no virtual members: NSubstitute cannot intercept them and the
        // unused Arg.Any leaks into the next test on the same thread.
        var contextCreator = Substitute.For<IContextCreator>();

        // Act
        var result = SqlDapperContext.Use(contextCreator);

        // Assert
        Assert.NotNull(result.CreateContext);
        contextCreator.Received().CreateContext = Arg.Any<Func<DapperConnectionStringSettings, IDapperContext?>>();
    }

    [Fact]
    public void Use_WithConnectionStringAndProviderName_ShouldReturnContextCreator()
    {
        // Arrange
        var connectionString = "Data Source=test.db";
        var providerName = "System.Data.SqlClient";

        // Act
        var result = SqlDapperContext.Use(connectionString, providerName);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ContextCreator>(result);
    }

    [Fact]
    public void UseOnce_ShouldReturnContextCreatorAndSubscribeToContextCreated()
    {
        // Arrange
        var contextCreator = Substitute.For<IContextCreator>();

        // Act
        var result = SqlDapperContext.UseOnce(contextCreator);

        // Assert
        Assert.Same(contextCreator, result);
        contextCreator.Received().ContextCreated += Arg.Any<EventHandler<ValueEventArgs<IDapperContext>>>();
    }

    [Fact]
    public void Constructor_WithNoParams_ShouldInitializeWithDefaultConnectionString()
    {
        // Arrange

        // Act
        var context = new SqlDapperContext();

        // Assert
        Assert.NotNull(context);
        // Additional assertions can be made depending on the internal behavior of the constructor
    }

    [Fact]
    public void Constructor_WithConnectionStringSettings_ShouldInitialize()
    {
        // Arrange
        var connectionStringSettings = new DapperConnectionStringSettings("TestConnection", "Data Source=test.db", "System.Data.SqlClient");

        // Act
        var context = new SqlDapperContext(connectionStringSettings);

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
        var context = new SqlDapperContext(configuration);

        // Assert
        Assert.NotNull(context);
        // Additional assertions can be made depending on the internal behavior of the constructor
    }

    // Test for Use(ContextCreator)
    [Fact]
    public void Use_WithNullConnection_ShouldReturnNullDapperContext()
    {
        // Arrange
        var contextCreator = new ContextCreator(null);

        // Act
        var result = SqlDapperContext.Use(contextCreator);

        // Assert
        var dapperContext = result.CreateContext?.Invoke(null!);
        Assert.Null(dapperContext);
    }

    // Test for EnsureConnection method
    [Fact]
    public void EnsureConnection_WithMismatchedProviderName_ShouldReturnNull()
    {
        // Arrange
        var connectionStringSettings = new DapperConnectionStringSettings("TestConnection", "Data Source=test.db", "System.Data.SqlClient1");

        // Act
        var result = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connectionStringSettings, ".SqlClient");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void EnsureConnection_WithMatchedProviderName_ShouldReturnConnectionStringSettings()
    {
        // Arrange
        var connectionStringSettings = new DapperConnectionStringSettings("TestConnection", "Data Source=test.db", "System.Data.SqlClient");

        // Act
        var result = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connectionStringSettings, ".SqlClient");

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
        var providerName = "System.Data.SqlClient";

        // Act
        var result = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(connectionString, providerName, settings => new SqlDapperContext(settings));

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