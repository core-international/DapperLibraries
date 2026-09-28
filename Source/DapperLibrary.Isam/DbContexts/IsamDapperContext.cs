using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;
using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using DapperLibrary.Data;
using Isam.Data.IsamClient;

namespace DapperLibrary.Isam.DbContexts;

/// <summary>
/// A <see cref="DapperContext" /> over any ISAM source the provider reaches. The format is the connection
/// string's business; the per-format contexts in this namespace write that connection string for you.
/// </summary>
public class IsamDapperContext : DapperContext
{
    private static readonly IDapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(IsamClientFactory).Namespace);

    /// <summary>The provider name a context of this family registers under.</summary>
    public static string ProviderName { get; } = typeof(IsamClientFactory).Namespace!;

    /// <summary>
    /// The connection string this family reads out of configuration when a context is built without one. A
    /// derived context's parameterless constructor chains to it, the base one's own does.
    /// </summary>
    protected static DapperConnectionStringSettings? ConfiguredSettings =>
        dapperConfigurationManager.ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead];

    public IsamDapperContext()
        : this(ConfiguredSettings)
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

    /// <summary>For a derived context that brings its own dialect, such as the workbook one.</summary>
    protected IsamDapperContext(IProviderFactory factory, DapperConnectionStringSettings? alias)
        : base(factory, alias, dapperConfigurationManager)
    {
    }

    /// <summary>For a derived context that brings its own dialect, such as the workbook one.</summary>
    protected IsamDapperContext(IProviderFactory factory, IConfiguration? configuration)
        : base(factory, configuration, dapperConfigurationManager)
    {
    }

    /// <summary>
    /// Names a connection string so a context can be built around it without going through configuration.
    /// </summary>
    protected internal static DapperConnectionStringSettings SettingsFor(string connectionString)
    {
        if (connectionString == null)
        {
            throw new ArgumentNullException(nameof(connectionString));
        }

        return new DapperConnectionStringSettings(
            DapperContextFactory.Instance.DefaultConnectionStringToRead, connectionString, ProviderName);
    }

    /// <summary>The creator the factory is currently registering through.</summary>
    protected static IContextCreator EnsureCreator()
    {
        return ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator();
    }

    public static IContextCreator Use()
    {
        return Use(EnsureCreator());
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        return Register(contextCreator, settings => new IsamDapperContext(settings));
    }

    public static IContextCreator Use(string connectionString, string providerName)
    {
        return Register(connectionString, providerName, settings => new IsamDapperContext(settings));
    }

    public static IContextCreator UseOnce()
    {
        return Once(Use());
    }

    public static IContextCreator UseOnce(IContextCreator contextCreator)
    {
        return Once(Use(contextCreator));
    }

    public static IContextCreator UseOnce(string connectionString, string providerName)
    {
        return Once(Use(connectionString, providerName));
    }

    /// <summary>
    /// Points <paramref name="contextCreator" /> at <paramref name="create" />, so that
    /// <see cref="DapperContextFactory" /> builds that context for a connection this provider owns.
    /// </summary>
    /// <remarks>
    /// Shared by every context in this family: they differ only in which type they construct, and a static
    /// method cannot be overridden, so each one hides the <c>Use</c> overloads and calls through to here.
    /// </remarks>
    protected static IContextCreator Register<TContext>(IContextCreator contextCreator,
        Func<DapperConnectionStringSettings?, TContext> create)
        where TContext : DapperContext
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = ProviderName;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, ProviderName) == null
                ? null
                : create(connection);

            contextCreator.RaiseContextCreated(dapperContext);
            if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
            {
                ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
            }

            return dapperContext;
        };

        return contextCreator;
    }

    /// <inheritdoc cref="Register{TContext}(IContextCreator,Func{DapperConnectionStringSettings,TContext})" />
    protected static IContextCreator Register<TContext>(string connectionString, string providerName,
        Func<DapperConnectionStringSettings?, TContext> create)
        where TContext : DapperContext
    {
        var contextCreator = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(
            connectionString,
            providerName,
            settings => create(settings)
        );
        return Register(contextCreator, create);
    }

    /// <summary>Makes <paramref name="contextCreator" /> unregister itself when its context is disposed.</summary>
    protected static IContextCreator Once(IContextCreator contextCreator)
    {
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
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
