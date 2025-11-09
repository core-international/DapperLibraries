using System.Data.OleDb;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;


namespace DapperLibrary.OleDb.DbContexts;

public class OleDbDapperContext : DapperContext
{
    private static DapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(OleDbCommand).Namespace);
#if NET35 || NET40
    public OleDbDapperContext() : base(new OleDbProviderFactory(), dapperConfigurationManager)
    {
    }
#endif

    public OleDbDapperContext(IConfiguration configuration) : base(new OleDbProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

}