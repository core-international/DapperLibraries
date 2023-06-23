#if NET461 || NET40 || NET45
extern alias ms;
using ConfigurationManagerAlias = ms::System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;
#endif
using System.Data.SQLite;
using DapperLibrary.SQLite;

namespace DapperLibrary.InMemory.DbContexts;

public class InMemoryDapperContext: SQLiteDapperContext
{
    private static ConnectionStringSettingsAlias _connectionStringSettings = new("ConnectionString",
        "Data Source=InMemory;Mode=Memory;Cache=Shared", typeof(SQLiteParameter).Namespace);

    public InMemoryDapperContext() : base(_connectionStringSettings)
    {
    }
}