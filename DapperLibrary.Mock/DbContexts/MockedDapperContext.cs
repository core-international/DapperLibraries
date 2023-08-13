#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConfigurationManagerAlias = ms::System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
using ConnectionStringSettingsAlias = System.Configuration.ConnectionStringSettings;
#endif
#if NET45 || NETSTANDARD || NET461
using Microsoft.Extensions.Configuration;
#endif
#if NET35 || NET40 || NET45
using DapperLibrary.Configuration;
#endif
using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;

namespace DapperLibrary.Mock.DbContexts;

public class MockedDapperContext : DapperContext
{
    public MockedDapperContext() : this(ConfigurationManagerAlias.ConnectionStrings[DefaultConnectionStringToRead])
    {
    }

    public MockedDapperContext(ConnectionStringSettingsAlias alias) : base(new MockProviderFactory(), alias)
    {
    }

    public MockedDapperContext(IConfiguration? configuration = null) : base(new MockProviderFactory(), configuration)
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
            var dapperContext = EnsureConnection(connection, "Mock") == null
                ? null
                : new MockedDapperContext(connection!);
            contextCreator.ContextCreated += (_, e) =>
            {
                if (e.Value != null)
                {
                    e.Value.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
                    e.Value.DatabaseModel.FormatDatetimeAsString = dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
                }
            };
            contextCreator.RaiseContextCreated(dapperContext);
            return dapperContext;
        };
        return contextCreator;
    }

    public static ContextCreator Use(string connectionString, string providerName)
    {
        var contextCreator = EnsureContextCreator(connectionString, providerName, connectionStringSettings => new MockedDapperContext(connectionStringSettings));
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