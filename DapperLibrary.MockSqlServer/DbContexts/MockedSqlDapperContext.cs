#nullable enable
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.Internals.SqlServer;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.MockSqlServer.DbContexts
{
    /// <summary>
    ///     MockedSqlDapperContext class.
    /// </summary>
    public static class MockedSqlDapperContext
    {
        /// <summary>
        ///     Gets the instance.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <returns></returns>
        public static DapperContext GetInstance(ILogger? logger)
        {
            return new LocalDbEnsurerInternal(logger).EnsureLocalDb();
        }

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        public static DapperContext GetInstance(ILogger? logger, string path)
        {
            return new LocalDbEnsurerInternal(logger).EnsureLocalDb(path);
        }

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        /// <returns></returns>
        public static DapperContext GetInstance()
        {
            return new LocalDbEnsurerInternal(null).EnsureLocalDb();
        }

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        public static DapperContext GetInstance(string path)
        {
            return new LocalDbEnsurerInternal(null).EnsureLocalDb(path);
        }
    }
}