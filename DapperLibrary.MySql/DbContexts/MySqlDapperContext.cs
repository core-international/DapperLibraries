using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;
using Microsoft.Extensions.Configuration;
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;

namespace DapperLibrary.MySql.DbContexts;

public class MySqlDapperContext : DapperContext
{
    public MySqlDapperContext()
        : this(ConfigurationManagerAlias.ConnectionStrings[DefaultConnectionStringToRead])
    {
    }

    public MySqlDapperContext(ConnectionStringSettingsAlias alias)
        : base(new MySqlProviderFactory(), alias)
    {
    }

    public MySqlDapperContext(IConfiguration? configuration = null)
        : base(new MySqlProviderFactory(), configuration)
    {
    }

    public static ContextCreator Use()
    {
        return Use(EnsureContextCreator());
    }

    public static ContextCreator Use(ContextCreator contextCreator)
    {
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = EnsureConnection(connection, ".MySql") == null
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
                        $"STR_TO_DATE('{dateTime:yyyy-MM-dd HH:mm:ss}', '%Y-%m-%d %H:%i:%s')";
                }
            };

            contextCreator.RaiseContextCreated(dapperContext);
            return dapperContext;
        };

        return contextCreator;
    }

    public static ContextCreator Use(string connectionString, string providerName)
    {
        var contextCreator = EnsureContextCreator(
            connectionString,
            providerName,
            connectionStringSettings => new MySqlDapperContext(connectionStringSettings)
        );
        return Use(contextCreator);
    }

    public static ContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    public static ContextCreator UseOnce(ContextCreator contextCreator)
    {
        contextCreator = Use(contextCreator);
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    public static ContextCreator UseOnce(string connectionString, string providerName)
    {
        var contextCreator = Use(connectionString, providerName);
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return Use(contextCreator);
    }

    private static void ContextCreator_ContextCreated(object sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            e.Value.Disposed += new DisposedHelper((ContextCreator)sender).Value_Disposed;
        }
    }
}