
#if NET461 || NET40 || NET45 || NET461
extern alias ms;
using ConfigurationManagerAlias = ms::System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;
#endif
#if NET45 || NET461 || NETSTANDARD
using Microsoft.Extensions.Configuration;
#endif
using System.Data.SQLite;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.SQLite;


public class SQLiteDapperContext : DapperContext
{
    private static ConnectionStringSettingsAlias _connectionStringSettings = new("ConnectionString", 
        "Data Source=InMemory;Mode=Memory;Cache=Shared", typeof(SQLiteParameter).Namespace);

    public static void UseSQLiteDapperContext()
    {
        CreateContext = connection =>
        {
            if (connection!=null && !connection.ProviderName.EndsWith(".SQLite"))
            {
                return null;
            }
            return new SQLiteDapperContext();
        };
    }

    public SQLiteDapperContext() : this(ConfigurationManagerAlias.ConnectionStrings[DefaultConnectionStringToRead])
    {
    }

    public SQLiteDapperContext(ConnectionStringSettingsAlias alias) : base(new SQLiteProviderFactory(), alias)
    {
    }

    public SQLiteDapperContext(IConfiguration? configuration = null) : base(new SQLiteProviderFactory(), configuration)
    {
    }

}