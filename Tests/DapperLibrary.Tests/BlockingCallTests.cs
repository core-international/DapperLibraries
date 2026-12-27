using System.Threading.Tasks.Wait;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests;

[Collection("Non-Parallel Collection")]
public class BlockingCallTests
{
    [Fact]
    public void Enter_HidesTheContextUntilDisposed_WithTheDefaultWaiter()
    {
        RunWithContext(context =>
        {
            using (BlockingCall.Enter())
            {
                Assert.Null(SynchronizationContext.Current);
            }

            Assert.Same(context, SynchronizationContext.Current);
        });
    }

    [Fact]
    public void Enter_KeepsTheContext_WithAReplacedWaiter()
    {
        var defaultWaiter = WaiterContainer.Instance.Waiter;
        try
        {
            WaiterContainer.Instance.Waiter = Substitute.For<IBaseWaiter>();
            RunWithContext(context =>
            {
                using (BlockingCall.Enter())
                {
                    Assert.Same(context, SynchronizationContext.Current);
                }
            });
        }
        finally
        {
            WaiterContainer.Instance.Waiter = defaultWaiter;
        }
    }

    private static void RunWithContext(Action<SynchronizationContext> action)
    {
        var previous = SynchronizationContext.Current;
        var context = new SynchronizationContext();
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            action(context);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }
}
