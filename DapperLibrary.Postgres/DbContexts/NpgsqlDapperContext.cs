using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;
using Microsoft.Extensions.Configuration;
using Npgsql; // PostgreSQL provider
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;

namespace DapperLibrary.Postgres.DbContexts
{
    public class NpgsqlDapperContext : DapperContext
    {
        public NpgsqlDapperContext()
            : this(ConfigurationManagerAlias.ConnectionStrings[DefaultConnectionStringToRead])
        {
        }

        public NpgsqlDapperContext(ConnectionStringSettingsAlias alias)
            : base(new NpgsqlProviderFactory(), alias)
        {
        }

        public NpgsqlDapperContext(IConfiguration? configuration = null)
            : base(new NpgsqlProviderFactory(), configuration)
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
                var dapperContext = EnsureConnection(connection, ".Npgsql") == null
                    ? null
                    : new NpgsqlDapperContext(connection!);

                contextCreator.ContextCreated += (_, e) =>
                {
                    if (e.Value != null)
                    {
                        // PostgreSQL uses SERIAL / IDENTITY / GENERATED ALWAYS AS IDENTITY
                        e.Value.DatabaseModel.IdentityInitializer = "GENERATED ALWAYS AS IDENTITY";

                        // PostgreSQL date literal format (ISO 8601, single quotes)
                        e.Value.DatabaseModel.FormatDatetimeAsString =
                            dateTime => $"TIMESTAMP '{dateTime:yyyy-MM-dd HH:mm:ss.fff}'";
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
                connectionStringSettings => new NpgsqlDapperContext(connectionStringSettings)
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
}
