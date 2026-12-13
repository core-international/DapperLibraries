using Microsoft.Extensions.Configuration;
using System;
using System.Data.SQLite;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;

namespace DapperLibrary.SQLite.DbContexts;


public class SQLiteDapperContext : DapperContext
{
    private static DapperConnectionStringSettings _connectionStringSettings = new("ConnectionString",
        "Data Source=InMemory;Mode=Memory;Cache=Shared", 
        typeof(SQLiteParameter).Namespace);

    private static readonly DapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(SQLiteConnection).Namespace);

    public static IContextCreator Use()
    {
        var contextCreator = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator();
        return Use(contextCreator);
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = typeof(SQLiteConnection).Namespace;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, typeof(SQLiteConnection).Namespace!) == null
                ? null
                : new SQLiteDapperContext(connection!);
            contextCreator.RaiseContextCreated(dapperContext);
            if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
            {
                ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
            }

            return dapperContext;
        };
        return contextCreator;
    }

    public static IContextCreator Use(string connectionString, string providerName)
    {
        var contextCreator = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(connectionString, providerName, 
            connectionStringSettings => new SQLiteDapperContext(connectionStringSettings));
        return Use(contextCreator);
    }

    public static IContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    private static void ContextCreator_ContextCreated(object sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            ((DapperContext)e.Value).Disposed += new DisposedHandler((ContextCreator)sender).Value_Disposed;
        }
    }

    public SQLiteDapperContext() : this(((IDapperConfigurationManager)dapperConfigurationManager).ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead])
    {
    }

    public SQLiteDapperContext(DapperConnectionStringSettings? alias) : base(new SQLiteProviderFactory(), alias, dapperConfigurationManager)
    {
    }

    public SQLiteDapperContext(IConfiguration? configuration = null) : 
        base(new SQLiteProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    /// <summary>
    /// Builds a context around a connection the caller already owns, by way of
    /// <see cref="SQLiteConnectionExtension.ToDapperContext" />. The cast never takes ownership: disposing the
    /// context leaves the connection open. Call <c>ToDapperContext(true)</c> when the context
    /// should close it instead.
    /// </summary>
    public static explicit operator SQLiteDapperContext(SQLiteConnection connection)
    {
#pragma warning disable CS8603
        return connection.ToDapperContext();
#pragma warning restore CS8603
    }
}
