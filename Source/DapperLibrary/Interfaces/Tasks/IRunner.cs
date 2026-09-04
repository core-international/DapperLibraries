using System;
using System.Threading.Tasks;

namespace DapperLibrary.Tasks;

public interface IRunner
{
    Task ExecuteAsync(Action function);
    Task<TResult> ExecuteAsync<TResult>(Func<TResult> function);
    Task ExecuteAsync(Func<Task> function);
    Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> function);
}