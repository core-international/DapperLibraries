using Xunit;

namespace DapperLibrary.Docker.Tests;

/// <summary>
/// The synchronous wrappers must not resume on the caller's context: xUnit's has one thread per core, so on a
/// small machine the blocked callers used up every thread their own continuations needed.
/// </summary>
public class SynchronizationContextTests
{
    [Fact]
    public Task DockerImageExists_DoesNotNeedTheCallersContext() =>
        AssertCompletesOnBlockedContext(() => DockerImage.Instance.Exists("dapperlibrary/does-not-exist:none"));

    [Fact]
    public Task DockerRunIsRunning_DoesNotNeedTheCallersContext() =>
        AssertCompletesOnBlockedContext(() => DockerRun.Instance.IsRunning());

    private static async Task AssertCompletesOnBlockedContext(Action action)
    {
        if (!await DockerRun.Instance.IsRunningAsync())
        {
            return;
        }

        var completed = new TaskCompletionSource();
        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new BlockedSynchronizationContext());
            try
            {
                action();
                completed.SetResult();
            }
            catch (Exception e)
            {
                completed.SetException(e);
            }
        }) { IsBackground = true };
        thread.Start();

        await completed.Task.WaitAsync(TimeSpan.FromSeconds(30));
    }

    // Never runs what is posted to it, like a context whose only thread is blocked.
    private sealed class BlockedSynchronizationContext : SynchronizationContext
    {
        public override void Post(SendOrPostCallback d, object? state)
        {
        }
    }
}
