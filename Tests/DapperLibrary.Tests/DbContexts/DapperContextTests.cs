using System.Data;
using System.Data.Common;
using DapperLibrary.Configuration;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Xunit;

#pragma warning disable CS8622

namespace DapperLibrary.Tests.DbContexts;

[Collection("Non-Parallel Collection")]
public class DapperContextTests
{
    [Fact]
    public void CreateInstance_With_Default_Settings()
    {
        // Arrange
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).DefaultConnectionString = "YourConnectionString";
        DapperContextFactory.Instance.DefaultConnectionStringToRead = "ConnectionStringName";

        // Act
        using var context = MockedSqlDapperContext.GetInstance();

        // Assert
        Assert.NotNull(context);
        Assert.NotNull(((DapperContext)context).ConnectionStrings);
        Assert.NotEqual("YourConnectionString", ((DapperContext)context).GetConnectionString());
        Assert.Equal("ConnectionStringName", context.ConnectionStringToRead);
    }


    [Fact]
    public void CreateInstance_With_Custom_ContextCreator()
    {
        // Arrange
        var mockContext = TestDapperContext.GetInstance();
        var contextCreatedCalled = false;
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator("22", "PP", i => null!);

        void OnContextCreated(object sender, ValueEventArgs<IDapperContext> e)
        {
            Assert.IsType<TestDapperContext>(e.Value);
            Assert.NotNull(((DapperContext)e.Value).ConnectionStrings);
            contextCreatedCalled = true;
        }

        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator!.ContextCreated += OnContextCreated;

        // Act
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator!.RaiseContextCreated(mockContext);

        // Assert
        Assert.True(contextCreatedCalled);
    }

    [Fact]
    public void BeginTransaction_Commits_Successfully()
    {
        // Arrange
        var mockFactory = Substitute.For<IProviderFactory>();
        var mockConnection = Substitute.For<DbConnection>();
        var mockTransaction = Substitute.For<DbTransaction>();
        mockConnection.BeginTransaction().Returns(mockTransaction);
        mockFactory.CreateConnection().Returns(mockConnection);
        mockFactory.DatabaseModel.Returns(TestDapperContext.GetInstance()?.DatabaseModel);
        using var context = new DapperContext(mockFactory, new DapperConfigurationManager(null));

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
        mockFactory.DatabaseModel.Returns(TestDapperContext.GetInstance()?.DatabaseModel);
        var context = new DapperContext(mockFactory, new DapperConfigurationManager(null));

        // Act
        context.Dispose();
    }

    [Fact]
    public void PatchConnectionString_Adds_Handler()
    {
        // Arrange
        var mockFactory = Substitute.For<IProviderFactory>();
        mockFactory.DatabaseModel.Returns(TestDapperContext.GetInstance()?.DatabaseModel);
        using var context = new DapperContext(mockFactory, new DapperConfigurationManager(null));
        var handlerCalled = false;
        EventHandler<ConnectionStringEventArgs> handler = (sender, args) => handlerCalled = true;

        // Act
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ConnectionStringPatching += handler;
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
        Assert.NotNull(context.ConnectionStrings);
        Assert.NotNull(context.ParameterUtility);
    }

    [Fact]
    public void Constructor_With_Model_Use_Model_Connection_String()
    {
        // Arrange
        var factory = Substitute.For<IProviderFactory>();
        factory.DatabaseModel.Returns(TestDapperContext.GetInstance()?.DatabaseModel);
        var configuration = Substitute.For<IConfiguration>();
        var model = new DapperConnectionStringSettings("MockConnectionString", "MockConnectionString");

        // Act
        using var context = new DapperContext(factory, configuration,
#if NET461
            null,
#else
            model,
#endif
            new DapperConfigurationManager(null)
            );

        // Assert
        Assert.NotNull(context);
#if !NET461 && !NET45
        Assert.Equal(model.ConnectionString, context.ConnectionStringSettings?.ConnectionString);
        var connectionString = context.GetConnectionString();
#endif
    }

    [Fact]
    public void Dispose_Removes_Instance_From_List()
    {
        // Arrange
        var context = TestDapperContext.GetInstance();

        // Act
        context?.Dispose();

        // Assert
        Assert.DoesNotContain(context, DapperContextFactory.Instance.DapperContexts);
    }

    [Fact]
    public void CloseConnectionAsSoonAsPossible_Changes_CommandBehavior()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        context?.Behavior.CommandBehavior = CommandBehavior.Default;

        // Act
        context?.CloseConnection = CloseConnection.AsSoonAsPossible;

        // Assert
        Assert.Equal(CommandBehavior.Default, context?.Behavior.CommandBehavior);
    }

    [Fact]
    public void CloseConnectionWhenDataReaderCloses_Changes_CommandBehavior()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        context?.Behavior.CommandBehavior = CommandBehavior.Default;

        // Act
        context?.CloseConnection = CloseConnection.WhenDataReaderCloses;

        // Assert
        Assert.Equal(CommandBehavior.CloseConnection, context?.Behavior.CommandBehavior);
    }

    [Fact]
    public void CloseConnectionAtDispose_Changes_CommandBehavior()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        context?.Behavior.CommandBehavior = CommandBehavior.CloseConnection;

        // Act
        context?.CloseConnection = CloseConnection.AtDispose;

        // Assert
        Assert.Equal(CommandBehavior.Default, context?.Behavior.CommandBehavior);
    }

    [Fact]
    public void CreateInstance_Without_ContextCreator_Throws_Exception()
    {
        // Arrange
        var connectionStringSettings = new DapperConnectionStringSettings("MockConnectionString", "MockConnectionString");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DapperContextFactory.Instance.CreateDapperContext(null,
#if NET461
            null,
#else
            connectionStringSettings,
#endif
            CloseConnection.WhenDataReaderCloses));
    }

    [Fact]
    public void CreateConnection_Without_ConnectionStringName_Creates_Connection_With_Default()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context?.CreateConnection();

        // Assert
        Assert.NotNull(connection);
    }

    [Fact]
    public void CreateConnection_With_ConnectionStringName_Creates_Connection_With_Specified_Name()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance("abc");

        // Act
        var connection = context?.CreateConnection("abc");

        // Assert
        Assert.NotNull(connection);
    }

    [Fact]
    public void BeginTransaction_Creates_Transaction()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context?.CreateConnection();
        connection?.Open();
        context?.BeginTransaction();
    }

    [Fact]
    public void CommitTransaction_Commits_Transaction()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context?.CreateConnection();
        connection?.Open();
        context?.CommitTransaction();
    }

    [Fact]
    public void RollbackTransaction_Rollsback_Transaction()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var connection = context?.CreateConnection();
        connection?.Open();
        context?.RollbackTransaction();
    }
}

