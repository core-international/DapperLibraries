using Microsoft.Extensions.Configuration;
using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
#if NET35 || NET40 || NET45
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;

namespace DapperLibrary.SqlServer.DbContexts;

public class SqlDapperContext : DapperContext
{
    private static readonly DapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(SqlCommand).Namespace);

    public SqlDapperContext() :
        this(((IDapperConfigurationManager)dapperConfigurationManager).ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead])
    {
    }

    public SqlDapperContext(DapperConnectionStringSettings? alias) : base(new SqlProviderFactory(), alias == null ? null : new DapperConnectionStringSettings(DapperContextFactory.Instance.DefaultConnectionStringToRead, alias.ConnectionString, alias.ProviderName), dapperConfigurationManager)
    {
    }

    public SqlDapperContext(IConfiguration? configuration = null) :
        base(new SqlProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    public static IContextCreator Use()
    {
        return Use(((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator());
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = typeof(SqlClientFactory).Namespace;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, typeof(SqlClientFactory).Namespace!) == null
                ? null
                : new SqlDapperContext(connection!);
            contextCreator.ContextCreated += (_, e) =>
            {
                if (e.Value != null)
                {
                    e.Value.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
                    e.Value.DatabaseModel.FormatDatetimeAsString = dateTime =>
                        $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
                }
            };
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
            connectionStringSettings => new SqlDapperContext(connectionStringSettings));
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
    /// <see cref="SqlConnectionExtension.ToDapperContext" />. The cast never takes ownership: disposing the
    /// context leaves the connection open. Call <c>ToDapperContext(true)</c> when the context
    /// should close it instead.
    /// </summary>
    public static explicit operator SqlDapperContext(SqlConnection connection)
    {
#pragma warning disable CS8603
        return connection.ToDapperContext();
#pragma warning restore CS8603
    }
}
