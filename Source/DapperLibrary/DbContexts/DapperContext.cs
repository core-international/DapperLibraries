using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using DapperLibrary.Configuration;
using DapperLibrary.Data;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.DbContexts.Schemas;
using DapperLibrary.Factory;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.DbContexts;

public partial class DapperContext : IDapperContext
{
    private readonly IConfiguration? _configuration;

    private readonly Dictionary<string, ICustomConnection> _customConnections = new();

    private readonly object _lockObject = new();

    public DapperContext(IProviderFactory factory, IDapperConfigurationManager dapperConfigurationManager) :
        this(factory, null, null, dapperConfigurationManager)
    {
    }

    public DapperContext(IProviderFactory factory, DapperConnectionStringSettings? settings,
        IDapperConfigurationManager dapperConfigurationManager) : this(factory, null,
        settings, dapperConfigurationManager)
    {
    }

    public DapperContext(IProviderFactory factory, IConfiguration? configuration,
        IDapperConfigurationManager dapperConfigurationManager) : this(factory, configuration,
        null, dapperConfigurationManager)
    {
    }

    public DapperContext(IProviderFactory factory, IConfiguration? configuration,
        DapperConnectionStringSettings? settings, IDapperConfigurationManager dapperConfigurationManager)
    {
        settings ??=
            dapperConfigurationManager.ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead];

        ConnectionStringToRead = DapperContextFactory.Instance.DefaultConnectionStringToRead;
        ConnectionStringSettings = settings;
        ConnectionStringToRead = settings?.Name ?? DapperContextFactory.Instance.DefaultConnectionStringToRead;
        _configuration = configuration;
        InitializeFactory(factory);
    }

    public DapperConnectionStringSettings? ConnectionStringSettings { get; set; }

    public IRunner Runner
    {
        get
        {
            field ??= new Runner(this);
            return field;
        }
        set;
    }

    public string AlternativeConnectionString { get; set; } = string.Empty;

    public virtual IProviderFactory Factory { get; internal set; } = null!;

    internal ParameterModel ParameterModel { get; } = new();

    public Dictionary<string, List<ConnectionWithDataReader>> Connections => Behavior.Connections;

    public IConnectionStrings ConnectionStrings
    {
        get
        {
            field ??= new ConnectionStrings(this);
            return field;
        }
        internal set;
    }

    public string? DbPathName { get; set; }

    public DbTransaction? Transaction { get; private set; }

    public IDapperOperations Operations
    {
        get
        {
            field ??= new Operations(this);
            return field;
        }
    }

    public ISchema Schema
    {
        // Cached like every other facade on this type. The documented usage
        // (context.Schema.ColumnNames["Orders"]) previously allocated a DatabaseSchema and its
        // helper graph on each access, which is per-iteration garbage inside a loop over tables.
        get
        {
            field ??= new DatabaseSchema(this);
            return field;
        }
    }

    public ICustomConnection this[string connectionStringToRead]
    {
        get
        {
            lock (_customConnections)
            {
                if (!_customConnections.TryGetValue(connectionStringToRead, out var customConnection))
                {
                    customConnection = new CustomConnection(connectionStringToRead, this);
                    _customConnections.Add(connectionStringToRead, customConnection);
                }

                return customConnection;
            }
        }
    }

    public int? CommandTimeout { get; set; }

    public bool PauseExecution { get; set; }

    public string ConnectionStringToRead { get; set; }

    public IDatabaseModel DatabaseModel { get; set; } = null!;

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
                    yield return connection.Connection;
                }
            }
        }
    }

    public bool ConvertNamesToUpperCase { get; set; }

    public CloseConnection CloseConnection
    {
        get
        {
            if (Behavior?.KeepOpen == false)
            {
                if (Behavior.CommandBehavior == CommandBehavior.Default)
                {
                    return CloseConnection.AsSoonAsPossible;
                }

                return CloseConnection.WhenDataReaderCloses;
            }

            return CloseConnection.AtDispose;
        }
        set
        {
            if (value == CloseConnection.AsSoonAsPossible)
            {
                Behavior.CommandBehavior = CommandBehavior.Default;
                Behavior.KeepOpen = false;
            }
            else if (value == CloseConnection.AtDispose)
            {
                Behavior.CommandBehavior = CommandBehavior.Default;
                Behavior.KeepOpen = true;
            }
            else
            {
                Behavior.CommandBehavior = CommandBehavior.CloseConnection;
                Behavior.KeepOpen = false;
            }
        }
    }

    private bool _disposed;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <param name="disposing">
    /// False when called from the finalizer. In that case the object graph is being torn down, so
    /// only the connections are released: taking the lock on the shared registry could stall the
    /// single finalizer thread, and raising <see cref="Disposed" /> could resurrect this instance
    /// or run arbitrary subscriber code on the finalizer thread.
    /// </param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        try
        {
            Behavior?.Dispose();
        }
        catch when (!disposing)
        {
            // An exception escaping a finalizer terminates the process.
        }

        if (!disposing)
        {
            return;
        }

        lock (DapperContextFactory.Instance.DapperContexts)
        {
            DapperContextFactory.Instance.DapperContexts.Remove(this);
        }

        Disposed?.Invoke(this, EventArgs.Empty);
    }

    public event CancelEventHandler? BeforeSaveTable;

    public event EventHandler<CommandDumpArgs>? CommandDumped;

    public DbTransaction BeginTransaction()
    {
        Transaction = CreateConnection().BeginTransaction();
        return Transaction;
    }

    public void CommitTransaction()
    {
        Transaction?.Commit();
        Transaction = null;
    }

    public void RollbackTransaction()
    {
        Transaction?.Rollback();
        Transaction = null;
    }

    public event EventHandler? Disposed;

    public void CloseConnectionAssociatedWithDataReader(DbDataReader firstDataReader)
    {
        lock (_lockObject)
        {
            foreach (var connectionsValue in Connections.Values)
            {
                for (var index = 0; index < connectionsValue.Count; index++)
                {
                    var connection = connectionsValue[index];
                    if (connection.DataReader == firstDataReader)
                    {
                        if (connection.OwnsConnection)
                        {
                            connection.Connection.Close();
                            connectionsValue.RemoveAt(index);
                        }
                        else
                        {
                            // A borrowed connection outlives the reader that was running on it: the
                            // caller lent it for the whole life of the context, so only the
                            // finished reader is forgotten and the connection stays tracked and
                            // open for the next operation.
                            connection.DataReader = null;
                        }

                        break;
                    }
                }
            }
        }
    }

    public virtual DbConnection CreateConnection()
    {
        return CreateConnection(ConnectionStringToRead);
    }

    public virtual DbConnection CreateConnection(string connectionStringName)
    {
        var s = GetConnectionString(connectionStringName);
        var connection =
            Behavior.GetConnectionsInConnectionBehaviorContainer(
                connectionStringName,
                s,
                out var connectionsByConnectionString);

        if (connection != null)
        {
            return connection;
        }

        var dbConnection = Factory.CreateConnection();
        if (string.IsNullOrEmpty(connectionStringName))
        {
            connectionStringName = DapperContextFactory.Instance.DefaultConnectionStringToRead;
        }

        var connectionString = s;
        if (dbConnection != null)
        {
            dbConnection.ConnectionString = connectionString;
            lock (_lockObject)
            {
                if (!Behavior.Connections
                        .ContainsKey(connectionStringName))
                {
                    Behavior.Connections.Add(connectionStringName, new List<ConnectionWithDataReader>());
                }

                for (var index = 0; index < Behavior.Connections[connectionStringName].Count; index++)
                {
                    var connectionWithDataReader =
                        Behavior.Connections[connectionStringName][index];
                    if (connectionWithDataReader.ConnectionString != connectionString)
                    {
                        connectionWithDataReader.Connection.Close();
                        Behavior.Connections[connectionStringName]
                            .Remove(connectionWithDataReader);
                        index--;
                    }
                }

                Behavior.Connections[connectionStringName].Add(
                    new ConnectionWithDataReader(dbConnection, connectionString, null));
            }
        }

        return dbConnection!;
    }

    public event EventHandler<DbCommandEventArgs>? DeleteCommandAvailable;

    public string GetConnectionString()
    {
        return GetConnectionString(ConnectionStringToRead);
    }

    public string GetConnectionString(string connectionStringName)
    {
        var modelConnectionString = ConnectionStringSettings == null
            ? _configuration?.GetConnectionString(connectionStringName)
            : ConnectionStringSettings.ConnectionString;

        // Resolution order, most specific first. The process-wide DefaultConnectionString used to
        // take precedence over the settings this context was constructed with, so one component
        // setting the global silently redirected every other context in the process - including
        // writes to a different database than the caller asked for. It is now only a fallback.
        var connectionString =
            !string.IsNullOrEmpty(modelConnectionString)
                ? modelConnectionString
                : ((DapperContextFactoryInternal)DapperContextFactory.Instance).DefaultConnectionString;

        if (string.IsNullOrEmpty(connectionString))
        {
            connectionString = AlternativeConnectionString;
        }

        var connectionStringEventArgs = new ConnectionStringEventArgs(connectionString ?? string.Empty);
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).InvokeConnectionStringPatching(
            connectionStringEventArgs);

        connectionString = connectionStringEventArgs.ConnectionString;
        return connectionString;
    }

    public event EventHandler<DbCommandEventArgs>? InsertCommandAvailable;

    public event EventHandler<DbCommandEventArgs>? UpdateCommandAvailable;

    private void InitializeFactory(IProviderFactory factory)
    {
        Factory = factory;
        DatabaseModel = Factory.DatabaseModel.Clone();

        // The provider factory configures its parameter model (Oracle's ':', ODBC's positional '?'),
        // but every command is prepared by this one, which used to keep the '@' default regardless.
        ParameterModel.CopyConventionsFrom((factory as ProviderFactoryBase)?.ParameterModel);
        lock (DapperContextFactory.Instance.DapperContexts)
        {
            DapperContextFactory.Instance.DapperContexts.Add(this);
        }

        DatabaseModel.CommandDumped += (_, e) => { CommandDumped?.Invoke(this, e); };
    }

    ~DapperContext()
    {
        Dispose(false);
    }
}