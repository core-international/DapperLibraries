using System.Data.Odbc;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Odbc.DbContexts;

public class OdbcDapperContext : DapperContext
{
    private static DapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(OdbcCommand).Namespace);
#if NET35 || NET40
    public OdbcDapperContext() : base(new OdbcProviderFactory(), dapperConfigurationManager)
    {
    }
#endif

    public OdbcDapperContext(IConfiguration configuration) : base(new OdbcProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

}