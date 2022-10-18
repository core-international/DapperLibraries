using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
#if NET5_0_OR_GREATER || NET45
using Microsoft.Extensions.Configuration;
#endif
#if NET35 || NET40
using DapperLibrary.Interfaces;
#endif


namespace DapperLibrary.OleDb.DbContexts
{
    /// <summary>
    /// Class SqlDapperContext.
    /// Implements the <see cref="DapperContext" />
    /// </summary>
    /// <seealso cref="DapperContext" />
    public class OleDbDapperContext : DapperContext
    {
#if NET35 || NET40

        /// <summary>
        /// Initializes a new instance of the <see cref="OleDbDapperContext"/> class.
        /// </summary>
        public OleDbDapperContext() : base(new OleDbProviderFactory())
        {
        }
#endif
        public OleDbDapperContext(IConfiguration configuration) : base(new OleDbProviderFactory(), configuration)
        {
        }
    }
}