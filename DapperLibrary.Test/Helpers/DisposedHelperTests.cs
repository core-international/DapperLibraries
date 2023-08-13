using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Helpers;

public class DisposedHelperTests
{
    [Fact]
    public void Value_Disposed_ShouldCallContextCreatorDispose()
    {
        //Arrange
        var contextCreatorMock=Substitute.For<ContextCreator>();
        var disposedHelper = new DisposedHelper(contextCreatorMock);
        var sender = new object();
        var eventArgs = EventArgs.Empty;

        //Act
        disposedHelper.Value_Disposed(sender, eventArgs);

        //Assert
        contextCreatorMock.Received(1).Dispose();
    }
}