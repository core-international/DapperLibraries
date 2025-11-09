using DapperLibrary.DbContexts.Creation;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Helpers;

public class DisposedHandlerTests
{
    [Fact]
    public void Value_Disposed_ShouldCallContextCreatorDispose()
    {
        //Arrange
        var contextCreatorMock=Substitute.For<ContextCreator>();
        var disposedHelper = new DisposedHandler(contextCreatorMock);
        var sender = new object();
        var eventArgs = EventArgs.Empty;

        //Act
        disposedHelper.Value_Disposed(sender, eventArgs);

        //Assert
        contextCreatorMock.Received(1).Dispose();
    }
}