using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
#if NETSTANDARD2_1 || NET45 || NET461
using Microsoft.Extensions.Configuration;
#endif


namespace DapperLibrary.OleDb.DbContexts
{
    public class OleDbDapperContext : DapperContext
    {
#if NET35 || NET40

        public OleDbDapperContext() : base(new OleDbProviderFactory())
        {
        }
#endif
        public OleDbDapperContext(IConfiguration configuration) : base(new OleDbProviderFactory(), configuration)
        {
        }
    }
}