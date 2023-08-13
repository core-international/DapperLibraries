#if NET461 || NET40 || NET45
extern alias ms;
using ConnectionStringSettingsAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;
#endif
#if NET35 || NET40 || NET45
using DapperLibrary.Configuration;
#endif
using System.Data.SQLite;
using DapperLibrary.DbContexts;
using DapperLibrary.SQLite.DbContexts;

namespace DapperLibrary.InMemory.DbContexts;

public class InMemoryDapperContext: SQLiteDapperContext
{
    private static readonly ConnectionStringSettingsAlias _connectionStringSettings = new("ConnectionString",
        "Data Source=InMemory;Mode=Memory;Cache=Shared", typeof(SQLiteParameter).Namespace);

    public new static ContextCreator Use()
    {
        var contextCreator = EnsureContextCreator(_connectionStringSettings.ConnectionString, _connectionStringSettings.ProviderName, connectionStringSettings => new InMemoryDapperContext());
        return Use(contextCreator);
    }

    public InMemoryDapperContext() : base(_connectionStringSettings)
    {
    }
}