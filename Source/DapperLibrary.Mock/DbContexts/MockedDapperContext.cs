using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using Mock.Data;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Mock.DbContexts;

public class MockedDapperContext : DapperContext
{
    public MockedDapperContext() : this(((IDapperConfigurationManager)new DapperConfigurationManager(typeof(IMockCommand).Namespace)).ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead])
    {
    }

    public MockedDapperContext(DapperConnectionStringSettings? alias) : base(new MockProviderFactory(), alias, new DapperConfigurationManager(typeof(IMockCommand).Namespace))
    {
    }

    public MockedDapperContext(IConfiguration? configuration = null) : 
        base(new MockProviderFactory(), configuration, new DapperConfigurationManager(typeof(IMockCommand).Namespace))
    {
    }

    public static IContextCreator Use()
    {
        return Use(((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator());
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = typeof(MockFactory).Namespace;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, typeof(MockFactory).Namespace) == null
                ? null
                : new MockedDapperContext(connection!);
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
            connectionStringSettings => new MockedDapperContext(connectionStringSettings));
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
}