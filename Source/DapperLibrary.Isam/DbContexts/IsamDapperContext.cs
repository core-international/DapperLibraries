using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;
using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using Isam.Data.IsamClient;

namespace DapperLibrary.Isam.DbContexts;

public class IsamDapperContext : DapperContext
{
    private static readonly IDapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(IsamClientFactory).Namespace);

    public IsamDapperContext()
        : this(dapperConfigurationManager.ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead])
    {
    }

    public IsamDapperContext(DapperConnectionStringSettings? alias)
        : base(new IsamProviderFactory(), alias, dapperConfigurationManager)
    {
    }

    public IsamDapperContext(IConfiguration? configuration = null)
        : base(new IsamProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    public static IContextCreator Use()
    {
        return Use(((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator());
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = typeof(IsamClientFactory).Namespace;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, typeof(IsamClientFactory).Namespace!) == null
                ? null
                : new IsamDapperContext(connection);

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
        var contextCreator = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(
            connectionString,
            providerName,
            settings => new IsamDapperContext(settings)
        );
        return Use(contextCreator);
    }

    public static IContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    public static IContextCreator UseOnce(IContextCreator contextCreator)
    {
        contextCreator = Use(contextCreator);
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    public static IContextCreator UseOnce(string connectionString, string providerName)
    {
        var contextCreator = Use(connectionString, providerName);
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return Use(contextCreator);
    }

    private static void ContextCreator_ContextCreated(object sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            e.Value.Disposed += new DisposedHandler((ContextCreator)sender).Value_Disposed;
        }
    }

    /// <summary>
    /// Builds a context around a connection the caller already owns, by way of
    /// <see cref="IsamConnectionExtension.ToDapperContext" />. The cast never takes ownership: disposing the
    /// context leaves the connection open. Call <c>ToDapperContext(true)</c> when the context
    /// should close it instead.
    /// </summary>
    public static explicit operator IsamDapperContext(IsamConnection connection)
    {
        return connection.ToDapperContext();
    }
}
