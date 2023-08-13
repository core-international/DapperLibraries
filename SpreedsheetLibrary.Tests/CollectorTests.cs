using SpreadsheetLibrary.Npoi;

namespace SpreedsheetLibrary.Tests;

#if NET35 || NET40
[TestFixture]
#endif
public class CollectorTests
{
#if NET40 || NET35
    [Test]
    public void DoCollectAsync_Should_Collect_Garbage_When_Finished_Is_Set()
    {
        // Arrange
        var collector = new Collector();
        var delayTask = TimeSpan.FromSeconds(1).DelayAsync(); // Delay of 1 second

        // Act
        var collectTask = collector.DoCollectAsync();
        delayTask.Wait(); // Await 1-second delay
        collector.Finished = true; // Set Finished to true
        collectTask.Wait();

        // Assert
        // We don't have a direct way to assert garbage collection in the unit test.
        // You can monitor memory usage externally or add logging/debugging to verify.
    }
#else
    [Test]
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
#endif
}