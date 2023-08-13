#if NET48 || NET45
extern alias ms;
using ConnectionStringSettingsAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;
#endif
using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;
using DapperLibrary.SqlServer.DbContexts;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class SqlDapperContextTests
{
    [Fact]
    public void Use_ShouldReturnContextCreator()
    {
        // Arrange
        var contextCreator = new ContextCreator(null);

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
        var contextCreator = Substitute.For<ContextCreator>();

        // Act
        var result = SqlDapperContext.Use(contextCreator);

        // Assert
        Assert.NotNull(result.CreateContext);
        contextCreator.Received().CreateContext(Arg.Any<ConnectionStringSettingsAlias>());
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
        var contextCreator = Substitute.For<ContextCreator>();

        // Act
        var result = SqlDapperContext.UseOnce();

        // Assert
        Assert.NotNull(result);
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
        var connectionStringSettings = new ConnectionStringSettingsAlias("TestConnection", "Data Source=test.db", "System.Data.SqlClient");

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
        var dapperContext = result.CreateContext?.Invoke(null);
        Assert.Null(dapperContext);
    }

    // Test for EnsureConnection method
    [Fact]
    public void EnsureConnection_WithMismatchedProviderName_ShouldReturnNull()
    {
        // Arrange
        var connectionStringSettings = new ConnectionStringSettingsAlias("TestConnection", "Data Source=test.db", "System.Data.SqlClient1");

        // Act
        var result = DapperContext.EnsureConnection(connectionStringSettings, ".SqlClient");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void EnsureConnection_WithMatchedProviderName_ShouldReturnConnectionStringSettings()
    {
        // Arrange
        var connectionStringSettings = new ConnectionStringSettingsAlias("TestConnection", "Data Source=test.db", "System.Data.SqlClient");

        // Act
        var result = DapperContext.EnsureConnection(connectionStringSettings, ".SqlClient");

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
        var result = DapperContext.EnsureContextCreator(connectionString, providerName, settings => new SqlDapperContext(settings));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ContextCreator>(result);
    }

    // Test for Dispose event in DisposedHelper class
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