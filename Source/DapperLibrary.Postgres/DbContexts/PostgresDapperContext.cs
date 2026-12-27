using System;
using System.Globalization;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace DapperLibrary.Postgres.DbContexts;

public class PostgresDapperContext : DapperContext
{
    private static readonly IDapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(NpgsqlCommand).Namespace);

    public PostgresDapperContext()
        : this(dapperConfigurationManager.ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead])
    {
    }

    public PostgresDapperContext(DapperConnectionStringSettings? alias)
        : base(new NpgsqlProviderFactory(), alias, dapperConfigurationManager)
    {
    }

    public PostgresDapperContext(IConfiguration? configuration = null)
        : base(new NpgsqlProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    public static IContextCreator Use()
    {
        return Use(((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator());
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = typeof(NpgsqlFactory).Namespace;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, typeof(NpgsqlFactory).Namespace) == null
                ? null
                : new PostgresDapperContext(connection!);

            contextCreator.ContextCreated += (_, e) =>
            {
                if (e.Value != null)
                {
                    // PostgreSQL uses SERIAL / IDENTITY / GENERATED ALWAYS AS IDENTITY
                    e.Value.DatabaseModel.IdentityInitializer = "GENERATED ALWAYS AS IDENTITY";

                    // PostgreSQL date literal format (ISO 8601, single quotes)
                    e.Value.DatabaseModel.FormatDatetimeAsString =
                        dateTime => $"TIMESTAMP '{dateTime.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)}'";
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
        var contextCreator = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(
            connectionString,
            providerName,
            connectionStringSettings => new PostgresDapperContext(connectionStringSettings)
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
    /// <see cref="NpgsqlConnectionExtension.ToDapperContext" />. The cast never takes ownership: disposing the
    /// context leaves the connection open. Call <c>ToDapperContext(true)</c> when the context
    /// should close it instead.
    /// </summary>
    public static explicit operator PostgresDapperContext(NpgsqlConnection connection)
    {
#pragma warning disable CS8603
        return connection.ToDapperContext();
#pragma warning restore CS8603
    }
}
