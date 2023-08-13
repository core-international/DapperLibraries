using System.Data;
using System.Data.Common;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Internals;

public class RowUpdatedEventContainerTests
{
    [Fact]
    public void Factory_RowUpdated_InvokeHandler()
    {
        // Arrange
        var mockRowUpdatedHandler = Substitute.For<EventHandler<RowUpdatedEventArgs>>();
        var rowUpdatedContainer = new RowUpdatedEventContainer(mockRowUpdatedHandler);
        var sender = new object();
        var rowUpdatedEventArgs = new RowUpdatedEventArgs(null!, null, StatementType.Insert, null!);

        // Act
        rowUpdatedContainer.Factory_RowUpdated(sender, rowUpdatedEventArgs);

        // Assert
        mockRowUpdatedHandler.Received(1).Invoke(sender, rowUpdatedEventArgs);
    }
}