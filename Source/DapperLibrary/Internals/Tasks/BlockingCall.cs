using System;
using System.Threading;
using System.Threading.Tasks.Wait;

namespace DapperLibrary;

/// <summary>
/// Hides the caller's synchronization context while a synchronous operation starts its asynchronous twin and waits
/// for it: the wait blocks the thread, so a continuation posted to that context would never run.
/// The work still starts on the caller's thread, which keeps thread-bound state such as an ambient transaction.
/// </summary>
internal readonly struct BlockingCall : IDisposable
{
    private readonly SynchronizationContext? _hiddenContext;

    private BlockingCall(SynchronizationContext hiddenContext)
    {
        _hiddenContext = hiddenContext;
    }

    public static BlockingCall Enter()
    {
        var context = SynchronizationContext.Current;
        // A replaced waiter may pump messages: it runs the continuations, and callbacks belong on the caller's thread.
        if (context == null || WaiterContainer.Instance.Waiter.GetType().Assembly != typeof(WaiterContainer).Assembly)
        {
            return default;
        }

        SynchronizationContext.SetSynchronizationContext(null);
        return new BlockingCall(context);
    }

    public void Dispose()
    {
        if (_hiddenContext != null)
        {
            SynchronizationContext.SetSynchronizationContext(_hiddenContext);
        }
    }
}
