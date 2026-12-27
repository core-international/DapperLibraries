using System;
using System.Threading.Tasks;

namespace DapperLibrary.Docker;

/// <summary>
/// Waits synchronously for asynchronous work, which runs on the thread pool: started on the caller's
/// synchronization context it would deadlock, because the wait blocks the thread its continuations need.
/// </summary>
internal static class BlockingTask
{
    public static void Run(Func<Task> function)
    {
        Task.Run(function).GetAwaiter().GetResult();
    }
}
