using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

#if NETFRAMEWORK || NETSTANDARD2_0
namespace DapperLibrary.Internals.Extensions
{
    internal static class DbTransactionExtension
    {
        public static Task RollbackAsync(this DbTransaction transaction, CancellationToken cancellationToken = default)
        {
            return new Func<Task>(() =>
            {
                transaction.Rollback();
                return TaskEx.CompletedTask;
            }).Run(cancellationToken);
        }

        public static Task CommitAsync(this DbTransaction transaction, CancellationToken cancellationToken = default)
        {
            return new Func<Task>(() =>
            {
                transaction.Commit();
                return TaskEx.CompletedTask;
            }).Run(cancellationToken);
        }
    }
}
#endif