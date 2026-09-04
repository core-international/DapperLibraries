using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.Enumerable;

internal class EnumerableContext
{
    private readonly DapperContext parent;
    private static readonly ConcurrentDictionary<(string, Type[]), 
        Func<DapperContext, object?[], object?>> _syncCache = new();
    private static readonly ConcurrentDictionary<(string, Type[]), 
        Func<DapperContext, object?[], Task<object?>>> _asyncCache = new();

    public EnumerableContext(DapperContext parent)
    {
        this.parent = parent;
    }

    public int? GetEnumerableReturnValue<T>(string methodName, params object?[] parameterValues)
    {
        var elementType = typeof(T).GetEnumerableElementType();
        if (elementType == null) return null;

        var key = (methodName, new[] { elementType });
        var invoker = _syncCache.GetOrAdd(key, k =>
        {
            var method = typeof(DapperContext).GetMethods(BindingFlags.Public | 
                                                          BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == methodName && m.GetParameters().Length == 
                    parameterValues.Length);

            if (method == null) return null!;

            var genericMethod = method.MakeGenericMethod(elementType);
            return CreateInvoker(genericMethod);
        });

        return (int?)invoker?.Invoke(parent, parameterValues);
    }

    public async Task<int?> GetEnumerableReturnValueAsync<T>(string methodName, 
        params object?[] parameterValues)
    {
        var elementType = typeof(T).GetEnumerableElementType();
        if (elementType == null) return null;

        var key = (methodName, new[] { elementType });
        var invoker = _asyncCache.GetOrAdd(key, k =>
        {
            var method = typeof(DapperContext).GetMethods(BindingFlags.Public | 
                                                          BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == methodName && m.GetParameters().Length == 
                    parameterValues.Length);

            if (method == null) return null!;

            var genericMethod = method.MakeGenericMethod(elementType);
            return CreateAsyncInvoker(genericMethod);
        });

        if (invoker == null) return null;
        return (int?)await invoker(parent, parameterValues);
    }

    private static Func<DapperContext, object?[], object?> CreateInvoker(MethodInfo method)
    {
        var ctxParam = Expression.Parameter(typeof(DapperContext), null);
        var argsParam = Expression.Parameter(typeof(object[]), null);

        var parameters = method.GetParameters()
            .Select((p, i) =>
                (Expression)Expression.Convert(Expression.ArrayIndex(argsParam, Expression.Constant(i)), 
                    p.ParameterType))
            .ToArray();

        var call = Expression.Call(ctxParam, method, parameters);
        var castResult = Expression.Convert(call, typeof(object));

        return Expression.Lambda<Func<DapperContext, object?[], object?>>(castResult, ctxParam, 
            argsParam).Compile();
    }

    private static Func<DapperContext, object?[], Task<object?>> CreateAsyncInvoker(MethodInfo method)
    {
        var ctxParam = Expression.Parameter(typeof(DapperContext), null);
        var argsParam = Expression.Parameter(typeof(object[]), null);

        var parameters = method.GetParameters()
            .Select((p, i) =>
                (Expression)Expression.Convert(Expression.ArrayIndex(argsParam, Expression.Constant(i)), 
                    p.ParameterType))
            .ToArray();

        var call = Expression.Call(ctxParam, method, parameters);
        var lambda = Expression.Lambda<Func<DapperContext, object?[], object>>(
            Expression.Convert(call, typeof(object)), ctxParam, argsParam);
        var syncInvoker = lambda.Compile();

        // Async bridge that awaits Task<T> and boxes the result
        return async (ctx, args) =>
        {
            var result = syncInvoker(ctx, args);

            if (result is Task task)
            {
                await task.ConfigureAwait(false);

                // Get Result if it's a Task<T>
                var resultProp = task.GetType().GetProperty("Result");
                var value = resultProp?.GetValue(task, null);
                return value;

                // Task with no result (Task)
            }

            // Synchronous value (should not happen here)
            return result;
        };
    }

}