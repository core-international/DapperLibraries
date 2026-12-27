using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Globalization;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;

namespace DapperLibrary.MySql.DbContexts;

public class MySqlDapperContext : DapperContext
{
    private static readonly IDapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(MySqlCommand).Namespace);

    public MySqlDapperContext()
        : this(dapperConfigurationManager.ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead])
    {
    }

    public MySqlDapperContext(DapperConnectionStringSettings? alias)
        : base(new MySqlProviderFactory(), alias, dapperConfigurationManager)
    {
    }

    public MySqlDapperContext(IConfiguration? configuration = null)
        : base(new MySqlProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    public static IContextCreator Use()
    {
        return Use(((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator());
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = typeof(MySqlCommand).Namespace;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, typeof(MySqlCommand).Namespace!) == null
                ? null
                : new MySqlDapperContext(connection!);

            contextCreator.ContextCreated += (_, e) =>
            {
                if (e.Value != null)
                {
                    // MySQL uses AUTO_INCREMENT instead of IDENTITY
                    e.Value.DatabaseModel.IdentityInitializer = "AUTO_INCREMENT";

                    // Use MySQL's STR_TO_DATE or literal DATETIME formatting
                    e.Value.DatabaseModel.FormatDatetimeAsString = dateTime =>
                        $"STR_TO_DATE('{dateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}', '%Y-%m-%d %H:%i:%s')";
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
            connectionStringSettings => new MySqlDapperContext(connectionStringSettings)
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
    /// <see cref="MySqlConnectionExtension.ToDapperContext" />. The cast never takes ownership: disposing the
    /// context leaves the connection open. Call <c>ToDapperContext(true)</c> when the context
    /// should close it instead.
    /// </summary>
    public static explicit operator MySqlDapperContext(MySqlConnection connection)
    {
#pragma warning disable CS8603
        return connection.ToDapperContext();
#pragma warning restore CS8603
    }
}
