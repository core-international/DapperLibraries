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

#if NET35 || NET40 || NET45 || NET461
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;
using DapperLibrary.Internals.Extensions;

#else
using ConnectionModelAlias = DapperLibrary.Model.ConnectionModel;
using DapperLibrary.Internals.Extensions;
#endif

namespace DapperLibrary.DbContexts;

/// <summary>
///     DapperContext class.
/// </summary>
public class DapperContext : IDisposable
{
    public static bool DefaultRunInMainTask = false;

    /// <summary>
    /// Gets or sets the create context.
    /// </summary>
    /// <value>
    /// The create context.
    /// </value>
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

    /// <summary>
    ///     The configuration
    /// </summary>
    private readonly IConfiguration? _configuration;

    /// <summary>
    ///     The model
    /// </summary>
    private readonly ConnectionModelAlias? _model;

    /// <summary>
    ///     The handler
    /// </summary>
    private EventHandler<ConnectionStringEventArgs> _handler = EmptyEventHandler;

    private DbTransaction? _transaction;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    public DapperContext(IProviderFactory factory) : this(factory, null, null)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="model">The model.</param>
    public DapperContext(IProviderFactory factory, ConnectionModelAlias? model) : this(factory, null, model)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="configuration">The configuration.</param>
    public DapperContext(IProviderFactory factory, IConfiguration? configuration) : this(factory, configuration, null)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="configuration">The configuration.</param>
    /// <param name="model">The model.</param>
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
        ParameterUtility = new ParameterUtilityInternal(Factory);
        lock (Instances)
        {
            Instances.Add(this);
        }

        Factory.DatabaseModel.CommandDumped += (s, e) => { CommandDumped?.Invoke(this, e); };
    }

    public static string DefaultConnectionStringToRead { get; set; } = "ConnectionString";

    public IParameterUtility ParameterUtility { get; }

    /// <summary>
    ///     Gets the data adapter initializer.
    /// </summary>
    /// <value>
    ///     The data adapter initializer.
    /// </value>
    public DataAdapterInitializer DataAdapterInitializer { get; }

    /// <summary>
    ///     Gets or sets the command behavior.
    /// </summary>
    /// <value>
    ///     The command behavior.
    /// </value>
    public CommandBehavior CommandBehavior
    {
        get => CommandBehaviorContainer.CommandBehavior;
        set => CommandBehaviorContainer.CommandBehavior = value;
    }

    internal static List<DapperContext> Instances { get; } = new();

    /// <summary>
    ///     Gets the handlers.
    /// </summary>
    /// <value>
    ///     The handlers.
    /// </value>
    public EventHandler<ConnectionStringEventArgs>[] Handlers => _handler.GetInvocationList()
        .Cast<EventHandler<ConnectionStringEventArgs>>().Where(e => e != EmptyEventHandler).ToArray();

    /// <summary>
    ///     Gets or sets the connection string to read.
    /// </summary>
    /// <value>The connection string to read.</value>
    public string ConnectionStringToRead { get; set; } = DefaultConnectionStringToRead;

    /// <summary>
    ///     Gets the factory.
    /// </summary>
    /// <value>The factory.</value>
    public IProviderFactory Factory { get; }

    /// <summary>
    ///     Gets the parameter model.
    /// </summary>
    /// <value>
    ///     The parameter model.
    /// </value>
    public ParameterModel ParameterModel { get; } = new();

    /// <summary>
    ///     Gets the command behavior container.
    /// </summary>
    /// <value>
    ///     The command behavior container.
    /// </value>
    internal CommandBehaviorContainer CommandBehaviorContainer { get; }

    /// <summary>
    ///     Gets the connections.
    /// </summary>
    /// <value>
    ///     The connections.
    /// </value>
    public Dictionary<string, List<Tuple>> Connections => CommandBehaviorContainer.Connections;

    /// <summary>
    ///     Gets or sets a value indicating whether run in main task.
    /// </summary>
    /// <value>
    ///     <c>true</c> if run in main task; otherwise, <c>false</c>.
    /// </value>
    public bool RunInMainTask { get; set; } = DefaultRunInMainTask;

    /// <summary>
    ///     Gets or sets the database model.
    /// </summary>
    /// <value>
    ///     The database model.
    /// </value>
    public DatabaseModel DatabaseModel => Factory.DatabaseModel;

    /// <summary>
    ///     Gets or sets a value indicating whether [dump command].
    /// </summary>
    /// <value>
    ///     <c>true</c> if [dump command]; otherwise, <c>false</c>.
    /// </value>
    public bool DumpCommand
    {
        get => DatabaseModel.DumpCommand;
        set => DatabaseModel.DumpCommand = value;
    }

    /// <summary>
    ///     Gets or sets a value indicating whether throw exceptions.
    /// </summary>
    /// <value>
    ///     <c>true</c> if throw exceptions; otherwise, <c>false</c>.
    /// </value>
    public bool ThrowExceptions { get; set; } = true;

    /// <summary>
    ///     Releases unmanaged and - optionally - managed resources.
    /// </summary>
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

    /// <summary>
    ///     Occurs before saving a data table.
    /// </summary>
    public event CancelEventHandler? BeforeSaveTable;

    /// <summary>
    ///     Closes the connection as soon as possible.
    /// </summary>
    public void CloseConnectionAsSoonAsPossible()
    {
        CommandBehavior = CommandBehavior.Default;
    }

    /// <summary>
    ///     Closes the connection when data reader closes.
    /// </summary>
    public void CloseConnectionWhenDataReaderCloses()
    {
        CommandBehavior = CommandBehavior.CloseConnection;
    }

    public event EventHandler<CommandDumpArgs>? CommandDumped;

    /// <summary>
    ///     Creates the connection.
    /// </summary>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <returns>IDbConnection.</returns>
    public DbConnection CreateConnection()
    {
        return CreateConnection(ConnectionStringToRead);
    }

    /// <summary>
    ///     Creates the connection.
    /// </summary>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <returns>IDbConnection.</returns>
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

    /// <summary>
    ///     Occurs when disposed.
    /// </summary>
    public event EventHandler? Disposed;

    /// <summary>
    ///     Gets the connection string.
    /// </summary>
    /// <returns></returns>
    public string? GetConnectionString()
    {
        return GetConnectionString(ConnectionStringToRead);
    }

    /// <summary>
    ///     Gets the connection string.
    /// </summary>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <returns></returns>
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

    /// <summary>
    ///     Occurs when [patch connection string].
    /// </summary>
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

    /// <summary>
    ///     Raises the <see cref="E:BeforeSaveTable" /> event.
    /// </summary>
    /// <param name="e">The <see cref="CancelEventArgs" /> instance containing the event data.</param>
    internal void OnBeforeSaveTable(CancelEventArgs e)
    {
        BeforeSaveTable?.Invoke(this, e);
    }

    private static void EmptyEventHandler(object s, ConnectionStringEventArgs e)
    {
    }

    /// <summary>
    ///     Finalizes an instance of the <see cref="DapperContext" /> class.
    /// </summary>
    ~DapperContext()
    {
        Dispose();
    }
}