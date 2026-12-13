using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Internals.DbContexts;
using DapperLibrary.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Factory;

internal class DapperContextFactoryInternal : IDapperContextFactory
{
    public Dictionary<(string ConnectionStringName, IDapperContext DapperContext), InstanceOnConnectionStringPatching>
        instancesOnConnectionStringPatching = new();

    public Func<IDatabaseModel, IDatabaseModel>? PostCreateDatabaseModel { get; set; }

    public void AddConnectionStringPatching(string connectionString, IDapperContext context, string? pathName,
        Func<IDetachDatabase> detachDb)
    {
        lock (instancesOnConnectionStringPatching)
        {
            if (!instancesOnConnectionStringPatching.ContainsKey((connectionString, context)))
            {
                var instanceOnConnectionStringPatching =
                    new InstanceOnConnectionStringPatching(connectionString, context);
                instancesOnConnectionStringPatching.Add((connectionString, context),
                    instanceOnConnectionStringPatching);
                ConnectionStringPatching +=
                    instanceOnConnectionStringPatching.OnInstanceOnConnectionStringPatching;
            }
        }

        ((DapperContext)context).Disposed += new ContextDisposedHandler(connectionString).DataBase_Disposed;
    }

    public void RemoveConnectionStringPatching(string connectionString, IDapperContext dataBase)
    {
        lock (instancesOnConnectionStringPatching)
        {
            if (instancesOnConnectionStringPatching.ContainsKey((connectionString, dataBase)))
            {
                var instanceOnConnectionStringPatcher =
                    instancesOnConnectionStringPatching[(connectionString, dataBase)];
                ConnectionStringPatching -=
                    instanceOnConnectionStringPatcher.OnInstanceOnConnectionStringPatching;
                instancesOnConnectionStringPatching.Remove((connectionString, dataBase));
            }
        }
    }

    public ILogger? GetDefaultLogger()
    {
        return LoggerFactoryContainer.Instance.LoggerFactory.GetLogger() as ILogger;
    }

    public IDapperContext? CreateDapperContext(CloseConnection closeConnection)
    {
        var contextCreator = ContextCreator;
        return CreateDapperContext(contextCreator, closeConnection);
    }

    public IDapperContext? CreateDapperContext(IContextCreator? contextCreator, CloseConnection closeConnection)
    {
        DapperConnectionStringSettings? connectionStringSettings;
        if (contextCreator != null &&
            !string.IsNullOrEmpty(DapperContextDefaults.GetInstance(contextCreator.GetLogger).ConnectionString) &&
            !string.IsNullOrEmpty(DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName))
        {
            connectionStringSettings =
                GenericConnectionModel.Instance.CreateInstance(DefaultConnectionStringToRead,
                    DapperContextDefaults.GetInstance(contextCreator.GetLogger).ConnectionString!,
                    DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName!);
        }
        else
        {
            connectionStringSettings = ((IDapperConfigurationManager)new DapperConfigurationManager(null)).ConnectionStrings[DefaultConnectionStringToRead];
        }

        return CreateDapperContext(contextCreator, connectionStringSettings, closeConnection);
    }

    public IDapperContext? CreateDapperContext(DapperConnectionStringSettings? connectionStringSettings,
        CloseConnection closeConnection)
    {
        var contextCreator = ContextCreator;
        return CreateDapperContext(contextCreator, connectionStringSettings, closeConnection);
    }

    public IDapperContext? CreateDapperContext(IContextCreator? contextCreator,
        DapperConnectionStringSettings? connectionStringSettings, CloseConnection closeConnection)
    {
        if (contextCreator is { CreateContext: not null })
        {
            var cancelValueEventArgs =
                ((ContextCreator)contextCreator).RaiseCreatingConnection(connectionStringSettings);
            if (cancelValueEventArgs.Cancel)
            {
                throw new InvalidOperationException(
                    "Creation of the DapperContext was cancelled by a CreatingConnection handler.");
            }

            var context = contextCreator.CreateContext.Invoke(cancelValueEventArgs.Value);
            var dapperContext = context ?? throw new InvalidOperationException(
                "The registered context creator returned no DapperContext. Check that Use()/UseOnce() " +
                "was called for the intended provider and that the connection string name resolves.");
            ((DapperContext)dapperContext).Disposed +=
                new DapperContextDefaultDisposeHandler(this, ((DapperContext)dapperContext).GetConnectionString())
                    .DapperContext_Disposed;
            dapperContext.CloseConnection = closeConnection;
            if (PostCreateDatabaseModel != null)
            {
                ((DapperContext)dapperContext).DatabaseModel = PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
            }
            if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
            {
                ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
            }

            return dapperContext;
        }

        throw new ArgumentException(
            @"No context creator with a CreateContext delegate is registered. Call <Provider>DapperContext.Use() first.",
            nameof(contextCreator));
    }

    public ContextCreator? ContextCreator { get; set; }
    public string? DefaultConnectionString { get; set; }
    public string DefaultConnectionStringToRead { get; set; } = "ConnectionString";
    public IList<IDapperContext> DapperContexts { get; } = new WeakDapperContextList();

    public ContextCreator EnsureContextCreator(string? connectionString, string? providerName,
        Func<DapperConnectionStringSettings, DapperContext> createDapperContext)
    {
        var contextCreator = EnsureContextCreator();
        var dapperContextDefaults = DapperContextDefaults.GetInstance(contextCreator.GetLogger);
        dapperContextDefaults.ConnectionString = connectionString;
        dapperContextDefaults.ProviderName = providerName;
        var connectionStringSettings = GenericConnectionModel.Instance.CreateInstance("ConnectionString",
            dapperContextDefaults.ConnectionString, dapperContextDefaults.ProviderName);
        contextCreator.CreateContext = _ =>
        {
            var dapperContext = EnsureConnection(connectionStringSettings, providerName) == null
                ? null
                : createDapperContext.Invoke(connectionStringSettings);
            contextCreator.RaiseContextCreated(dapperContext);
            if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
            {
                ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
            }

            return dapperContext;
        };
        return contextCreator;
    }

    public DapperConnectionStringSettings? EnsureConnection(DapperConnectionStringSettings? connectionStringSettings,
        string providerName)
    {
        if (connectionStringSettings != null && !connectionStringSettings.ProviderName.IsNullOrEmpty() &&
            !(connectionStringSettings.ProviderName?.EndsWith(providerName) ?? false))
        {
            return null;
        }

        if (connectionStringSettings == null)
        {
            var connectionStrings = new DapperConfigurationManager(providerName).ConnectionStrings;
            connectionStringSettings = connectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead];
        }
        return connectionStringSettings;
    }

    public ContextCreator EnsureContextCreator()
    {
        ContextCreator = new ContextCreator(ContextCreator);
        return ContextCreator;
    }

    private EventHandler<ConnectionStringEventArgs>? connectionStringPatching = (_, _) => { };

    public event EventHandler<ConnectionStringEventArgs>? ConnectionStringPatching
    {
        add
        {
            if (connectionStringPatching != null)
            {
                connectionStringPatching += value;
            }
        }
        remove
        {
            if (connectionStringPatching != null)
            {
                connectionStringPatching -= value;
            }
        }
    }

    public void InvokeConnectionStringPatching(ConnectionStringEventArgs connectionStringEventArgs)
    {
        connectionStringPatching?.Invoke(this, connectionStringEventArgs);
    }
}