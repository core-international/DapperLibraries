using System.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
#if NET45 || NETSTANDARD || NET461
using Microsoft.Extensions.Configuration;
#endif
#if NET35 || NET40
using DapperLibrary.Interfaces;
#endif
using DapperLibrary.Internals.Extensions;


namespace DapperLibrary.SqlServer.DbContexts;

#if NET35 || NET40 || NET45 || NET461
    extern alias ms;
    using ConfigurationManagerAlias = ms::System.Configuration.ConfigurationManager;
    using ConnectionStringSettingsAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;
#endif

public class SqlDapperContext : DapperContext
{
    public static void UseSqlDapperContext()
    {
        CreateContext = connection =>
        {
            if (connection!=null && !connection.ProviderName.EndsWith(".SqlClient"))
            {
                return null;
            }
            return new SqlDapperContext();
        };
    }

    public SqlDapperContext() : this(ConfigurationManagerAlias.ConnectionStrings[DefaultConnectionStringToRead])
    {
    }

    public SqlDapperContext(ConnectionStringSettingsAlias alias) : base(new SqlProviderFactory(), alias)
    {
    }

    public SqlDapperContext(IConfiguration? configuration = null) : base(new SqlProviderFactory(), configuration)
    {
    }

}