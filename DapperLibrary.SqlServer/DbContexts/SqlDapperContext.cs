using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.SqlServer.DbContexts
{
    public class SqlDapperContext : DapperContext
    {
#if NET35 || NET45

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