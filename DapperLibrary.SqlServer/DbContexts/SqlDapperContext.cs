using DapperLibrary.DbContexts;
#if NET45 || NETSTANDARD
using Microsoft.Extensions.Configuration;
#else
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
#else
        public SqlDapperContext(IConfiguration configuration) : base(configuration, new SqlProviderFactory())
        {
        }
#endif
    }
}