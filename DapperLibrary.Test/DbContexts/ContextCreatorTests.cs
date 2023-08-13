using System.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test.DbContexts;

public class ContextCreatorTests
{
    [Fact]
    public void Dispose_ResetsContextCreator()
    {
        // Arrange
        var originalContextCreator = new ContextCreator(null);
        var contextCreator = new ContextCreator(originalContextCreator);

        // Act
        contextCreator.Dispose();

        // Assert
        Assert.Same(originalContextCreator, DapperContext.ContextCreator);
        Assert.Null(contextCreator.CreateContext);
    }

    [Fact]
    public void RaiseContextCreated_InvokesContextCreatedEvent()
    {
        // Arrange
        var contextCreator = new ContextCreator(null);
        DapperContext.ContextCreator = contextCreator;

        bool eventInvoked = false;
        contextCreator.ContextCreated += (_, _) => eventInvoked = true;

        // Act
        contextCreator.RaiseContextCreated(MockedSqlDapperContext.GetInstance());

        // Assert
        Assert.True(eventInvoked);
    }

    [Fact]
    public void RaiseCreatingConnection_InvokesCreatingConnectionEvent()
    {
        // Arrange
        var contextCreator = new ContextCreator(null);
        bool eventInvoked = false;
        contextCreator.CreatingConnection += (_, _) => eventInvoked = true;

        // Act
        contextCreator.RaiseCreatingConnection(
#if NET461 || NET45
            null
#else
            new ConnectionStringSettings()
#endif
            );

        // Assert
        Assert.True(eventInvoked);
    }

    [Fact]
    public void CreateContext_ReturnsDapperContext()
    {
        // Arrange
        var contextCreator = new ContextCreator(null);
        contextCreator.CreateContext = _ => MockedSqlDapperContext.GetInstance();

        // Act
        var result = contextCreator.CreateContext?.Invoke(
#if NET461 || NET45
            null
#else
            new ConnectionStringSettings()
#endif
            );

        // Assert
        Assert.NotNull(result);
        Assert.IsType<SqlDapperContext>(result);
    }
}