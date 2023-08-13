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
#if NET35 || NET40 || NET45
using DapperLibrary.Configuration;
#endif
using System.Data.SQLite;
using DapperLibrary.DbContexts;
using System;
using DapperLibrary.Helpers;

namespace DapperLibrary.SQLite.DbContexts;


public class SQLiteDapperContext : DapperContext
{
    private static ConnectionStringSettingsAlias _connectionStringSettings = new("ConnectionString",
        "Data Source=InMemory;Mode=Memory;Cache=Shared", typeof(SQLiteParameter).Namespace);

    public static ContextCreator Use()
    {
        var contextCreator = EnsureContextCreator();
        return Use(contextCreator);
    }

    public static ContextCreator Use(ContextCreator contextCreator)
    {
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = EnsureConnection(connection, ".SQLite") == null
                ? null
                : new SQLiteDapperContext(connection!);
            contextCreator.RaiseContextCreated(dapperContext);
            return dapperContext;
        };
        return contextCreator;
    }

    public static ContextCreator Use(string connectionString, string providerName)
    {
        var contextCreator = EnsureContextCreator(connectionString, providerName, connectionStringSettings => new SQLiteDapperContext(connectionStringSettings));
        return Use(contextCreator);
    }

    public static ContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    private static void ContextCreator_ContextCreated(object sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            e.Value.Disposed += new DisposedHelper((ContextCreator)sender).Value_Disposed;
        }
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