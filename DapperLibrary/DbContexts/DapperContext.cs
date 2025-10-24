#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ms::System.Configuration;
#endif
#if !NET35 && !NET40 && !NET45
using Microsoft.Extensions.Configuration;
#endif
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Cache;
using DapperLibrary.Configuration;
using DapperLibrary.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts.Enumerable;
using DapperLibrary.DbContexts.Initialization;
using DapperLibrary.DbContexts.LowLevel;
using DapperLibrary.Helpers;
using DapperLibrary.Model;
using DapperLibrary.Tasks;
#if NET45
using Microsoft.Extensions.Configuration;
#endif
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary.DbContexts;

#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConfigurationManagerAlias = ms::System.Configuration.ConfigurationManager;
using ConnectionModelAlias = ConnectionStringSettings;

#else
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;
using ConfigurationManagerAlias = System.Configuration.ConfigurationManager;
#endif

public partial class DapperContext : IDapperContext, IDapperContextInternal, IDapperContextUsingParameters
{
    private readonly IConfiguration? _configuration;

    public ConnectionModelAlias? ConnectionStringModel { get; set; }

    private EventHandler<ConnectionStringEventArgs> _handler = EmptyEventHandler;
    private readonly object _lockObject = new();

    private DbTransaction? _transaction;
    private ILowLevelDapperContext? lowLevel;
    private EnumerableContext enumerableContext = null!;

    public DapperContext(IProviderFactory factory) : this(factory, null, null)
    {
    }

    public DapperContext(IProviderFactory factory, ConnectionModelAlias? model) : this(factory, null, model)
    {
    }

    public DapperContext(IProviderFactory factory, IConfiguration? configuration) : this(factory, configuration, null)
    {
    }

    public DapperContext(IProviderFactory factory, IConfiguration? configuration, ConnectionModelAlias? model)
    {
        if (model == null)
        {
            model = ConfigurationManagerAlias.ConnectionStrings[DefaultConnectionStringToRead];
        }

        ConnectionStringToRead = DefaultConnectionStringToRead;
        ConnectionStringModel = model;
        ConnectionStringToRead = model?.Name??string.Empty;
        ((IDapperContextInternal)this).CommandBehaviorHelper = new CommandBehaviorHandler();
        Runner = new Runner(this);
        DataAdapterInitializer = new DataAdapterInitializer();
        DataAdapterInitializer.GetInsertCommand += (_, e) => { GetInsertCommand?.Invoke(this, e); };
        DataAdapterInitializer.GetUpdateCommand += (_, e) => { GetUpdateCommand?.Invoke(this, e); };
        DataAdapterInitializer.GetDeleteCommand += (_, e) => { GetDeleteCommand?.Invoke(this, e); };
        _configuration = configuration;
        Factory = factory;
        ConnectionString = new ConnectionStringHelper(this);
        ParameterUtility = new ParameterHelper(this, Factory);
        lock (Instances)
        {
            Instances.Add(this);
        }

        Factory.DatabaseModel.CommandDumped += (_, e) => { CommandDumped?.Invoke(this, e); };
    }

    public IRunner Runner { get; set; }

    public ILowLevelDapperContext LowLevel
    {
        get
        {
            lowLevel ??= new LowLevelDapperContext(this);
            return lowLevel;
        }
    }

    internal EnumerableContext EnumerableContext
    {
        get
        {
            enumerableContext ??= new EnumerableContext(this);
            return enumerableContext;
        }
    }

    public static ContextCreator? ContextCreator { get; set; }

    public static string? DefaultConnectionString { get; set; }

    public static string DefaultConnectionStringToRead { get; set; } = "ConnectionString";

    internal static List<IDapperContext> Instances { get; } = new();

    public bool PauseExecution { get; set; }

    public IParameterUtility ParameterUtility { get; }

    public DataAdapterInitializer DataAdapterInitializer { get; }

    public CommandBehavior CommandBehavior
    {
        get => ((IDapperContextInternal)this).CommandBehaviorHelper!.CommandBehavior;
        set => ((IDapperContextInternal)this).CommandBehaviorHelper!.CommandBehavior = value;
    }

    public EventHandler<ConnectionStringEventArgs>[] Handlers => _handler.GetInvocationList()
        .Cast<EventHandler<ConnectionStringEventArgs>>().Where(e => e != EmptyEventHandler).ToArray();

    public string ConnectionStringToRead { get; set; }

    public IProviderFactory Factory { get; internal set; }

    public ParameterModel ParameterModel { get; } = new();

    public Dictionary<string, List<Tuple>> Connections =>
        ((IDapperContextInternal)this).CommandBehaviorHelper!.Connections;

    public IDatabaseModel DatabaseModel => Factory.DatabaseModel;

    public bool DumpCommand
    {
        get => DatabaseModel.DumpCommand;
        set => DatabaseModel.DumpCommand = value;
    }

    public bool ThrowExceptions { get; set; } = true;

    public Exception? Exception { get; set; }

    public IEnumerable<DbConnection> AllocatedConnections
    {
        get
        {
            foreach (var connectionsValue in Connections.Values)
            {
                foreach (var connection in connectionsValue)
                {
                    yield return connection.Item1;
                }
            }
        }
    }

    public bool ConvertNamesToUpperCase
    {
        get;
        set;
    }

    public virtual DataTable GetSchemaTable(string? tableName, out string cacheKey)
    {
        cacheKey = $"select * from {this.EncloseInIdentifiers(tableName)} where 0=1";
        var commandText = cacheKey;
        var dataTable = CacheUtility.Instance.GetValueFromCache(cacheKey, () =>
        {
            using var dataReader = GetDataReader(CommandBehavior.KeyInfo | CommandBehavior.SchemaOnly, commandText);
            return dataReader?.GetSchemaTable();
        })!;
        return dataTable;
    }

    public void Dispose()
    {
        ((IDapperContextInternal)this).CommandBehaviorHelper?.Dispose();
        lock (Instances)
        {
            Instances.Remove(this);
        }

        GC.SuppressFinalize(this);
        Disposed?.Invoke(this, EventArgs.Empty);
    }

    public event CancelEventHandler? BeforeSaveTable;

    public void CloseConnectionAsSoonAsPossible()
    {
        CommandBehavior = CommandBehavior.Default;
    }

    public void CloseConnectionWhenDataReaderCloses()
    {
        CommandBehavior = CommandBehavior.CloseConnection;
    }

    public event EventHandler<CommandDumpArgs>? CommandDumped;

    public virtual DbConnection CreateConnection()
    {
        return CreateConnection(ConnectionStringToRead);
    }

    public virtual DbConnection CreateConnection(string connectionStringName)
    {
        var connection =
            ((IDapperContextInternal)this).CommandBehaviorHelper!.GetConnectionsInConnectionBehaviorContainer(
                connectionStringName,
                out var connectionsByConnectionString);

        if (connection != null)
        {
            return connection;
        }

        var dbConnection = Factory.CreateConnection();
        var connectionString = GetConnectionString(connectionStringName);
        if (dbConnection != null)
        {
            dbConnection.ConnectionString = connectionString;
            lock (_lockObject)
            {
                connectionsByConnectionString.Add(new Tuple(dbConnection, null));
            }
        }

        return dbConnection!;
    }

    public DbTransaction BeginTransaction()
    {
        _transaction = CreateConnection().BeginTransaction();
        return _transaction;
    }

    public void CommitTransaction()
    {
        _transaction?.Commit();
        _transaction = null;
    }

    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction = null;
    }

    public event EventHandler? Disposed;

    public IConnectionStringHelper ConnectionString { get; }
    public string? DbPathName { get; set; }

    public string GetConnectionString()
    {
        return GetConnectionString(ConnectionStringToRead);
    }

    public string GetConnectionString(string connectionStringName)
    {
        var modelConnectionString = ConnectionStringModel == null
            ? _configuration?.GetConnectionString(connectionStringName)
            : ConnectionStringModel.ConnectionString;
        var connectionString = string.IsNullOrEmpty(DefaultConnectionString)
            ? modelConnectionString
            : DefaultConnectionString;
        var connectionStringEventArgs = new ConnectionStringEventArgs(connectionString ?? string.Empty);
        _handler.Invoke(this, connectionStringEventArgs);

        connectionString = connectionStringEventArgs.ConnectionString;
        return connectionString;
    }

    public event EventHandler<DbCommandEventArgs>? GetDeleteCommand;

    public event EventHandler<DbCommandEventArgs>? GetInsertCommand;

    public event EventHandler<DbCommandEventArgs>? GetUpdateCommand;

    public event EventHandler<ConnectionStringEventArgs>? PatchConnectionString
    {
        add
        {
            if (value != null)
            {
                _handler += value;
                Dispose();
            }
        }
        remove
        {
            if (value != null)
            {
#pragma warning disable CS8601
                _handler -= value;
#pragma warning restore CS8601
                Dispose();
            }
        }
    }

    public void CloseConnectionAssociatedWithDataReader(DbDataReader firstDataReader)
    {
        lock (_lockObject)
        {
            foreach (var connectionsValue in Connections.Values)
            {
                for (var index = 0; index < connectionsValue.Count; index++)
                {
                    var connection = connectionsValue[index];
                    if (connection.Item2 == firstDataReader)
                    {
                        connection.Item1.Close();
                        connectionsValue.RemoveAt(index);
                        break;
                    }
                }
            }
        }
    }

    CommandBehaviorHandler? IDapperContextInternal.CommandBehaviorHelper { get; set; }

    public DbTransaction? Transaction => _transaction;

    void IDapperContextInternal.OnBeforeSaveTable(CancelEventArgs e)
    {
        BeforeSaveTable?.Invoke(this, e);
    }

    public static IDapperContext CreateInstance()
    {
        var contextCreator = ContextCreator;
        return CreateInstance(contextCreator);
    }
    public static IDapperContext CreateInstance(ContextCreator? contextCreator)
    {
        ConnectionModelAlias connectionStringSettings;
        if (!string.IsNullOrEmpty(DapperContextDefaults.Instance.ConnectionString) &&
            !string.IsNullOrEmpty(DapperContextDefaults.Instance.ProviderName))
        {
            connectionStringSettings =
                GenericConnectionModel.Instance.CreateInstance(DefaultConnectionStringToRead,
                    DapperContextDefaults.Instance.ConnectionString!,
                    DapperContextDefaults.Instance.ProviderName!);
        }
        else
        {
            connectionStringSettings = ConfigurationManagerAlias.ConnectionStrings[DefaultConnectionStringToRead];
        }

        return CreateInstance(contextCreator, connectionStringSettings);
    }

    public static IDapperContext CreateInstance(ConnectionModelAlias? connectionStringSettings)
    {
        var contextCreator = ContextCreator;
        return CreateInstance(contextCreator, connectionStringSettings);
    }

    public static IDapperContext CreateInstance(ContextCreator? contextCreator,
        ConnectionModelAlias? connectionStringSettings)
    {
        if (contextCreator is { CreateContext: not null })
        {
            var cancelValueEventArgs = contextCreator.RaiseCreatingConnection(connectionStringSettings);
            if (cancelValueEventArgs.Cancel)
            {
                throw new InvalidOperationException();
            }

            var dapperContext = contextCreator.CreateContext.Invoke(cancelValueEventArgs.Value) ??
                                throw new InvalidOperationException();
            return dapperContext;
        }

        throw new ArgumentException(nameof(contextCreator));
    }

    public static ContextCreator EnsureContextCreator(string connectionString, string providerName,
        Func<ConnectionModelAlias, DapperContext> createDapperContext)
    {
        var contextCreator = EnsureContextCreator();
        DapperContextDefaults.Instance.ConnectionString = connectionString;
        DapperContextDefaults.Instance.ProviderName = providerName;
        var connectionStringSettings = GenericConnectionModel.Instance.CreateInstance("ConnectionString",
            DapperContextDefaults.Instance.ConnectionString, DapperContextDefaults.Instance.ProviderName);
        contextCreator.CreateContext = _ =>
        {
            var dapperContext = EnsureConnection(connectionStringSettings, ".SqlClient") == null
                ? null
                : createDapperContext.Invoke(connectionStringSettings);
            contextCreator.RaiseContextCreated(dapperContext);
            return dapperContext;
        };
        return contextCreator;
    }

    protected internal static ConnectionModelAlias? EnsureConnection(ConnectionModelAlias? connectionStringSettings,
        string alias)
    {
        if (connectionStringSettings != null && !connectionStringSettings.ProviderName.EndsWith(alias))
        {
            return null;
        }

        return connectionStringSettings;
    }

    protected static ContextCreator EnsureContextCreator()
    {
        ContextCreator = new ContextCreator(ContextCreator);
        return ContextCreator;
    }

    private static void EmptyEventHandler(object s, ConnectionStringEventArgs e)
    {
    }

    ~DapperContext()
    {
        Dispose();
    }
}