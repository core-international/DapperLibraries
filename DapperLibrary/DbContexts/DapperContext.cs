#if !NET35 && !NET40
using Microsoft.Extensions.Configuration;
#endif
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts.Initialization;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Model;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
using DapperLibrary.Internals.Extensions;
using CoreLibrary.Utility.Wait;
using DapperLibrary.Exceptions;

namespace DapperLibrary.DbContexts;

#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConnectionModelAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;
#endif

public class DapperContext : IDisposable
{
    public bool PauseExecution { get; set; }

    public static bool DefaultRunInMainTask => TaskWaiterContainer.Dispatcher != null;

    public static Func<ConnectionModelAlias?, DapperContext?>? CreateContext { get; set; }

    public static DapperContext? CreateInstance()
    {
        return CreateInstance(null);
    }

    public static DapperContext? CreateInstance(ConnectionModelAlias? connection)
    {
        if (CreateContext!=null)
        {
            return CreateContext.Invoke(connection);
        }

        throw new ArgumentException(nameof(CreateContext));
    }

    private readonly IConfiguration? _configuration;

    private readonly ConnectionModelAlias? _model;

    private EventHandler<ConnectionStringEventArgs> _handler = EmptyEventHandler;

    private DbTransaction? _transaction;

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
        _model = model;
        CommandBehaviorContainer = new CommandBehaviorContainer();
        DataAdapterInitializer = new DataAdapterInitializer();
        DataAdapterInitializer.GetInsertCommand += (_, e) => { GetInsertCommand?.Invoke(this, e); };
        DataAdapterInitializer.GetUpdateCommand += (_, e) => { GetUpdateCommand?.Invoke(this, e); };
        DataAdapterInitializer.GetDeleteCommand += (_, e) => { GetDeleteCommand?.Invoke(this, e); };
        _configuration = configuration;
        Factory = factory;
        ParameterUtility = new ParameterUtilityInternal(this, Factory);
        lock (Instances)
        {
            Instances.Add(this);
        }

        Factory.DatabaseModel.CommandDumped += (s, e) => { CommandDumped?.Invoke(this, e); };
    }

    public static string DefaultConnectionStringToRead { get; set; } = "ConnectionString";

    public IParameterUtility ParameterUtility { get; }

    public DataAdapterInitializer DataAdapterInitializer { get; }

    public CommandBehavior CommandBehavior
    {
        get => CommandBehaviorContainer.CommandBehavior;
        set => CommandBehaviorContainer.CommandBehavior = value;
    }

    internal static List<DapperContext> Instances { get; } = new();

    public EventHandler<ConnectionStringEventArgs>[] Handlers => _handler.GetInvocationList()
        .Cast<EventHandler<ConnectionStringEventArgs>>().Where(e => e != EmptyEventHandler).ToArray();

    public string ConnectionStringToRead { get; set; } = DefaultConnectionStringToRead;

    public IProviderFactory Factory { get; }

    public ParameterModel ParameterModel { get; } = new();

    internal CommandBehaviorContainer CommandBehaviorContainer { get; }

    public Dictionary<string, List<Tuple>> Connections => CommandBehaviorContainer.Connections;

    public bool RunInMainTask { get; set; } = DefaultRunInMainTask;

    public DatabaseModel DatabaseModel => Factory.DatabaseModel;

    public bool DumpCommand
    {
        get => DatabaseModel.DumpCommand;
        set => DatabaseModel.DumpCommand = value;
    }

    public bool ThrowExceptions { get; set; } = true;

    public Exception Exception { get; set; }

    public void Dispose()
    {
        CommandBehaviorContainer.Dispose();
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

    public DbConnection CreateConnection()
    {
        return CreateConnection(ConnectionStringToRead);
    }

    public DbConnection CreateConnection(string connectionStringName)
    {
        var connection =
            CommandBehaviorContainer.GetConnectionsInConnectionBehaviorContainer(connectionStringName,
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
            lock (Connections)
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

    public string? GetConnectionString()
    {
        return GetConnectionString(ConnectionStringToRead);
    }

    public string? GetConnectionString(string connectionStringName)
    {
        var connectionString = _model == null
            ? _configuration?.GetConnectionString(connectionStringName)
            : _model.ConnectionString;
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

    internal void OnBeforeSaveTable(CancelEventArgs e)
    {
        BeforeSaveTable?.Invoke(this, e);
    }

    private static void EmptyEventHandler(object s, ConnectionStringEventArgs e)
    {
    }

    ~DapperContext()
    {
        Dispose();
    }
}