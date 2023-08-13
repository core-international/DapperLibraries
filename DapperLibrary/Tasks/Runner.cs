using System;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Tasks;

public class Runner : IRunner
{
    private readonly IDapperContext? _context;

    internal Runner(IDapperContext? context)
    {
        _context = context;
    }

    public static IRunner Instance { get; } = new Runner(null);

    public Task ExecuteAsync(Action function)
    {
        var taskCompletionSource = new TaskCompletionSource<int>();
        new Action(() =>
        {
            function.Invoke();
            taskCompletionSource.SetResult(0);
        }).Invoke();
        return taskCompletionSource.Task;
    }

    public Task<TResult> ExecuteAsync<TResult>(Func<TResult> function)
    {
        var taskCompletionSource = new TaskCompletionSource<TResult>();

        new Action(() =>
        {
            var invoke = function.Invoke();
            taskCompletionSource.SetResult(invoke);
        }).Invoke();
        return taskCompletionSource.Task;
    }

    public Task ExecuteAsync(Func<Task> function)
    {
        return function.Invoke();
    }

    public Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> function)
    {
        return function.Invoke();
    }
}