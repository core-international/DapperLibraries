using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

/// <summary>
/// The synchronous operations wait for asynchronous code. On a thread whose synchronization context is served by
/// that same thread (WinForms, WPF, ASP.NET) they must not leave a continuation for it, or they never return.
/// </summary>
[Collection("Non-Parallel Collection")]
public class SynchronousOperationsOnBlockedContextTests
{
    // The delay makes the server answer after the call has gone asynchronous.
    private const string SlowSelect = "waitfor delay '00:00:00.200'; select 42 as F1";

    [Fact]
    public Task GetScalar_Returns() =>
        RunOnBlockedContext(context => Assert.Equal(42, context.Operations.GetScalar<int>(SlowSelect)));

    [Fact]
    public Task SetData_Returns() =>
        RunOnBlockedContext(context => context.Operations.SetData("waitfor delay '00:00:00.200'"));

    [Fact]
    public Task GetDataTable_Returns() =>
        RunOnBlockedContext(context => Assert.Equal(1, context.Operations.GetDataTable(SlowSelect)!.Rows.Count));

    [Fact]
    public Task GetDataReader_Returns() =>
        RunOnBlockedContext(context =>
        {
            using var reader = context.Operations.GetDataReader(SlowSelect);
            Assert.True(reader!.Read());
        });

    [Fact]
    public Task CallersContextIsRestored() =>
        RunOnBlockedContext(context =>
        {
            var before = SynchronizationContext.Current;
            context.Operations.GetScalar<int>(SlowSelect);
            Assert.Same(before, SynchronizationContext.Current);
        });

    private static async Task RunOnBlockedContext(Action<IDapperContext> action)
    {
        var completed = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                using var context = MockedSqlDapperContext.GetInstance();
                // Starts LocalDB if needed, outside the time limit.
                context!.Operations.GetScalar<int>("select 1");
                SynchronizationContext.SetSynchronizationContext(new BlockedSynchronizationContext());
                action(context);
                completed.SetResult(true);
            }
            catch (Exception e)
            {
                completed.TrySetException(e);
            }
        }) { IsBackground = true };
        thread.Start();

        var finished = await Task.WhenAny(completed.Task, Task.Delay(TimeSpan.FromSeconds(20)));
        Assert.True(finished == completed.Task, "The synchronous operation deadlocked.");
        await completed.Task;
    }

    // Never runs what is posted to it, like a context whose only thread is blocked.
    private sealed class BlockedSynchronizationContext : SynchronizationContext
    {
        public override void Post(SendOrPostCallback d, object? state)
        {
        }
    }
}
