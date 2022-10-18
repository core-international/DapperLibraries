using DapperLibrary.DbContexts;
#if NET45 || NETSTANDARD
using Microsoft.Extensions.Configuration;
#endif
#if NET35 || NET40
using DapperLibrary.Interfaces;
#endif

namespace DapperLibrary.SqlServer.DbContexts
{
    /// <summary>
    /// Class SqlDapperContext.
    /// Implements the <see cref="DapperContext" />
    /// </summary>
    /// <seealso cref="DapperContext" />
    public class SqlDapperContext : DapperContext
    {
#if NET35 || NET40

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlDapperContext"/> class.
        /// </summary>
        public SqlDapperContext() : base(new SqlProviderFactory())
        {
        }
#endif

        public SqlDapperContext(IConfiguration? configuration) : base(new SqlProviderFactory(), configuration)
        {
        }
    }
}