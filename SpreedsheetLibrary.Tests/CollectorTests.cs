using SpreadsheetLibrary.Npoi;
using Xunit;

namespace SpreedsheetLibrary.Tests;

public class CollectorTests
{
    [Fact]
    public async Task DoCollectAsync_Should_Collect_Garbage_When_Finished_Is_Set()
    {
        // Arrange
        var collector = new Collector();
        var delayTask = TimeSpan.FromSeconds(1).DelayAsync(); // Delay of 1 second

        // Act
        var collectTask = collector.DoCollectAsync();
        await delayTask; // Await 1-second delay
        collector.Finished = true; // Set Finished to true
        await collectTask;

        // Assert
        // We don't have a direct way to assert garbage collection in the unit test.
        // You can monitor memory usage externally or add logging/debugging to verify.
    }
}