using System;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Tasks;

public static class DapperTask
{
    public static Task Run(this DapperContext? context, Action function)
    {
        if (context?.RunInMainTask?? DapperContext.DefaultRunInMainTask)
        {
            new Func<int>(() =>
            {
                function.Invoke();
                return 0;
            }).FromResult();
        }

        return function.Run();
    }

    public static Task<TResult> Run<TResult>(this DapperContext? contect, Func<TResult> function)
    {
        if (contect?.RunInMainTask?? DapperContext.DefaultRunInMainTask)
        {
            return function.Invoke().FromResult();
        }

        return function.Run();
    }

    public static Task Run(this DapperContext? context, Func<Task> function)
    {
        if (context?.RunInMainTask?? DapperContext.DefaultRunInMainTask)
        {
            new Func<int>(() =>
            {
                function.Invoke();
                return 0;
            }).FromResult();
        }

        return function.Run();
    }

    public static Task<TResult> Run<TResult>(this DapperContext? context, Func<Task<TResult>> function)
    {
        if (context?.RunInMainTask?? DapperContext.DefaultRunInMainTask)
        {
            return function.Invoke();
        }

        return function.Run();
    }
}