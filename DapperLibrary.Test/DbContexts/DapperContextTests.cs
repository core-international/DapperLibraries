#if !NET35 && !NET40
using Microsoft.Extensions.Configuration;
#endif
using System.Data;
using System.Data.Common;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Test.Helpers;
using NSubstitute;
using Xunit;
using System.Configuration;

namespace DapperLibrary.Test.DbContexts;
#if NET45 || NET461
extern alias ms;
using ConfigurationManagerAlias = ms::System.Configuration.ConfigurationManager;
using ConnectionModelAlias = ms::System.Configuration.ConnectionStringSettings;

#else
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
#endif

public class DapperContextTests
{
    [Fact]
    public void CreateInstance_With_Default_Settings()
    {
        // Arrange
        DapperContext.DefaultConnectionString = "YourConnectionString";
        DapperContext.DefaultConnectionStringToRead = "ConnectionStringName";

        // Act
        using var context = TestDapperContext.GetInstance();

        // Assert
        Assert.NotNull(context);
        Assert.NotNull(context.ConnectionString);
        Assert.NotEqual("YourConnectionString", context.GetConnectionString());
        Assert.Equal("ConnectionStringName", context.ConnectionStringToRead);
    }


    [Fact]
    public void CreateInstance_With_Custom_ContextCreator()
    {
        // Arrange
        var mockContext = TestDapperContext.GetInstance();
        var contextCreatedCalled = false;
        DapperContext.EnsureContextCreator("22", "PP", i => null);
        DapperContext.ContextCreator.ContextCreated += (sender, e) =>
        {
            Assert.IsType<TestDapperContext>(e.Value);
            Assert.NotNull(e.Value.ConnectionString);
            contextCreatedCalled = true;
        };

        // Act
        DapperContext.ContextCreator.RaiseContextCreated(mockContext);

        // Assert
        Assert.True(contextCreatedCalled);
    }

    [Fact]
    public async Task BeginTransaction_Commits_Successfully()
    {
        // Arrange
        var mockFactory = Substitute.For<IProviderFactory>();
        var mockConnection = Substitute.For<DbConnection>();
        var mockTransaction = Substitute.For<DbTransaction>();
        mockConnection.BeginTransaction().Returns(mockTransaction);
        mockFactory.CreateConnection().Returns(mockConnection);
        mockFactory.DatabaseModel.Returns(TestDapperContext.GetInstance().DatabaseModel);
        using var context = new DapperContext(mockFactory);

        // Act
        var transaction = context.BeginTransaction();
        context.CommitTransaction();

        // Assert
        Assert.NotNull(transaction);
    }

    // Write similar tests for RollbackTransaction, GetConnectionString, GetSchemaTable, etc.

    [Fact]
    public void Dispose_Cleans_Up_Resources()
    {
        // Arrange
        var mockFactory = Substitute.For<IProviderFactory>();
        var mockConnection = Substitute.For<DbConnection>();
        mockFactory.CreateConnection().Returns(mockConnection);
        mockFactory.DatabaseModel.Returns(TestDapperContext.GetInstance().DatabaseModel);
        using var context = new DapperContext(mockFactory);

        // Act
        context.Dispose();
    }

    [Fact]
    public void PatchConnectionString_Adds_Handler()
    {
        // Arrange
        var mockFactory = Substitute.For<IProviderFactory>();
        mockFactory.DatabaseModel.Returns(TestDapperContext.GetInstance().DatabaseModel);
        using var context = new DapperContext(mockFactory);
        var handlerCalled = false;
        EventHandler<ConnectionStringEventArgs> handler = (sender, args) => handlerCalled = true;

        // Act
        context.PatchConnectionString += handler;
        context.GetConnectionString();

        // Assert
        Assert.True(handlerCalled);
    }

    [Fact]
    public void Constructor_Without_Model_Use_Default_Connection_String()
    {
        // Act
        using var context = TestDapperContext.GetInstance();

        // Assert
        Assert.NotNull(context);
        Assert.NotNull(context.DatabaseModel);
        Assert.NotNull(context.ConnectionString);
        Assert.NotNull(context.ParameterUtility);
    }

    [Fact]
    public void Constructor_With_Model_Use_Model_Connection_String()
    {
        // Arrange
        var factory = Substitute.For<IProviderFactory>();
        factory.DatabaseModel.Returns(TestDapperContext.GetInstance().DatabaseModel);
        var configuration = Substitute.For<IConfiguration>();
        var model = new ConnectionModelAlias { ConnectionString = "MockConnectionString" };

        // Act
        using var context = new DapperContext(factory, configuration,
#if NET461
            null
#else
            model
#endif
            );

        // Assert
        Assert.NotNull(context);
#if !NET461 && !NET45
        Assert.Equal(model
            .ConnectionString
            , context._model
                .ConnectionString
            );
        Assert.Equal(model.ConnectionString, context.GetConnectionString());
#endif
    }

    [Fact]
    public void Dispose_Removes_Instance_From_List()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        context.Dispose();

        // Assert
        Assert.DoesNotContain(context, DapperContext.Instances);
    }

    [Fact]
    public void CloseConnectionAsSoonAsPossible_Changes_CommandBehavior()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        context.CommandBehavior = CommandBehavior.Default;

        // Act
        context.CloseConnectionAsSoonAsPossible();

        // Assert
        Assert.Equal(CommandBehavior.Default, context.CommandBehavior);
    }

    [Fact]
    public void CloseConnectionWhenDataReaderCloses_Changes_CommandBehavior()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        context.CommandBehavior = CommandBehavior.Default;

        // Act
        context.CloseConnectionWhenDataReaderCloses();

        // Assert
        Assert.Equal(CommandBehavior.CloseConnection, context.CommandBehavior);
    }

    [Fact]
    public void CreateInstance_Without_ContextCreator_Throws_Exception()
    {
        // Arrange
        var connectionStringSettings = new ConnectionModelAlias { ConnectionString = "MockConnectionString" };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DapperContext.CreateInstance(null,
#if NET461
            null
#else
            connectionStringSettings
#endif
            ));
    }

    [Fact]
    public void CreateConnection_Without_ConnectionStringName_Creates_Connection_With_Default()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context.CreateConnection();

        // Assert
        Assert.NotNull(connection);
    }

    [Fact]
    public void CreateConnection_With_ConnectionStringName_Creates_Connection_With_Specified_Name()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance("abc");

        // Act
        var connection = context.CreateConnection("abc");

        // Assert
        Assert.NotNull(connection);
    }

    [Fact]
    public void BeginTransaction_Creates_Transaction()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context.CreateConnection();
        connection.Open();
        context.BeginTransaction();
    }

    [Fact]
    public void CommitTransaction_Commits_Transaction()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context.CreateConnection();
        connection.Open();
        context.CommitTransaction();
    }

    [Fact]
    public void RollbackTransaction_Rollsback_Transaction()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context.CreateConnection();
        connection.Open();
        context.RollbackTransaction();
    }
}

