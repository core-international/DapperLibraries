#if NET461 || NET40 || NET45 || NET461
extern alias ms;
using ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
using ConfigurationManager = ms::System.Configuration.ConfigurationManager;
#else
using ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
using ConfigurationManager = System.Configuration.ConfigurationManager;
#endif
#if NET45 || NET461 || NETSTANDARD
using Microsoft.Extensions.Configuration;
#endif
#if NET35 || NET40 || NET45
using DapperLibrary.Configuration;
#endif
using System;
using System.Data.SQLite;
using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;

namespace DapperLibrary.SQLite.DbContexts;


public class SQLiteDapperContext : DapperContext
{
    private static ConnectionStringSettings _connectionStringSettings = new("ConnectionString",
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

    public SQLiteDapperContext() : this(ConfigurationManager.ConnectionStrings[DefaultConnectionStringToRead])
    {
    }

    public SQLiteDapperContext(ConnectionStringSettings alias) : base(new SQLiteProviderFactory(), alias)
    {
    }

    public SQLiteDapperContext(IConfiguration? configuration = null) : base(new SQLiteProviderFactory(), configuration)
    {
    }

}