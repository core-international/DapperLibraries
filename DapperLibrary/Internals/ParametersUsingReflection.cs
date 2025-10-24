#if NET40_OR_GREATER || NETSTANDARD

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Dapper;

namespace DapperLibrary
{
    internal static class ParametersUsingReflection
    {
        private static readonly ConcurrentDictionary<Type, Func<object, DynamicParameters>> _paramConverters = new();

        public static DynamicParameters ToDynamicParameters(object? param)
        {
            if (param == null)
                return new DynamicParameters();

            if (param is DynamicParameters dp)
                return dp;

            if (param is IEnumerable<KeyValuePair<string, object>> dictionary)
                return new DynamicParameters(dictionary);

            var converter = _paramConverters.GetOrAdd(param.GetType(), CreateConverter);
            return converter(param);
        }

        private static Func<object, DynamicParameters> CreateConverter(Type type)
        {
            var paramObj = Expression.Parameter(typeof(object), "param");
            var typedParam = Expression.Convert(paramObj, type);

            var resultVar = Expression.Variable(typeof(DynamicParameters), "result");
            var newResult = Expression.New(typeof(DynamicParameters));

            var addMethod = typeof(DynamicParameters).GetMethod("Add", new[] { typeof(string), typeof(object) })!;

            var bodyExpressions = new List<Expression>
            {
                Expression.Assign(resultVar, newResult)
            };

            foreach (var prop in type.GetProperties().Where(p => p.GetGetMethod() != null))
            {
                var propAccess = Expression.Property(typedParam, prop);
                var addCall = Expression.Call(
                    resultVar,
                    addMethod,
                    Expression.Constant(prop.Name),
                    Expression.Convert(propAccess, typeof(object))
                );
                bodyExpressions.Add(addCall);
            }

            bodyExpressions.Add(resultVar);

            var body = Expression.Block(new[] { resultVar }, bodyExpressions);

            return Expression.Lambda<Func<object, DynamicParameters>>(body, paramObj).Compile();
        }
    }
}

#endif