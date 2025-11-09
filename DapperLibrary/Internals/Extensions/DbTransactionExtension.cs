#if NETFRAMEWORK || NETSTANDARD2_0
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace DapperLibrary
{
    internal static class DbTransactionExtension
    {
        extension(DbTransaction transaction)
        {
            public Task RollbackAsync(CancellationToken cancellationToken = default)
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

            public Task CommitAsync(CancellationToken cancellationToken = default)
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
}
#endif