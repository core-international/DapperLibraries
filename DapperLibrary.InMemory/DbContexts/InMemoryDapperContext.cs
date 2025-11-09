using System.Data.SQLite;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using DapperLibrary.SQLite.DbContexts;

namespace DapperLibrary.InMemory.DbContexts;

public class InMemoryDapperContext: SQLiteDapperContext
{
    private static readonly DapperConnectionStringSettings _connectionStringSettings = new("ConnectionString",
        "Data Source=InMemory;Mode=Memory;Cache=Shared", 
        typeof(SQLiteParameter).Namespace!);

    public new static IContextCreator Use()
    {
        var contextCreator = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(_connectionStringSettings.ConnectionString, 
            _connectionStringSettings.ProviderName, connectionStringSettings => 
                new InMemoryDapperContext());
        return Use(contextCreator);
    }

    public InMemoryDapperContext() : base(_connectionStringSettings)
    {
    }
}