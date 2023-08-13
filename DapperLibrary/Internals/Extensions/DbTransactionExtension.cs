#if NETFRAMEWORK || NETSTANDARD2_0
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace DapperLibrary
{
    internal static class DbTransactionExtension
    {
        public static Task RollbackAsync(this DbTransaction transaction, CancellationToken cancellationToken = default)
        {
            return new Func<Task>(() =>
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return TaskEx.CanceledTask;
                }
                transaction.Rollback();
                return TaskEx.CompletedTask;
            }).Run(cancellationToken);
        }

        public static Task CommitAsync(this DbTransaction transaction, CancellationToken cancellationToken = default)
        {
            return new Func<Task>(() =>
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return TaskEx.CanceledTask;
                }
                transaction.Commit();
                return TaskEx.CompletedTask;
            }).Run(cancellationToken);
        }
    }
}
#endif