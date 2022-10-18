using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals;
using DapperLibrary.Model;
#if NET35 || NET40
using DapperLibrary.Configuration;
using DapperLibrary.Internals;
#else
using Microsoft.Extensions.Configuration;
#endif
#if NET35
using Tuple = DapperLibrary.Model.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

#else
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#endif

namespace DapperLibrary.DbContexts;

/// <summary>
///     DapperContext class.
/// </summary>
public class DapperContext : IDisposable
{
    /// <summary>
    ///     The configuration
    /// </summary>
    private readonly IConfiguration? _configuration;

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

#if NET35 || NET40
    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    public DapperContext(IProviderFactory factory)
    {
        _configuration = new NetConfiguration();
        Factory = factory;
        CommandBehaviorContainer = new CommandBehaviorContainer();
        lock (Instances)
        {
            Instances.Add(this);
        }
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="configuration">The configuration.</param>
    public DapperContext(IProviderFactory factory, IConfiguration? configuration)
    {
        _configuration = configuration;
        Factory = factory;
        CommandBehaviorContainer = new CommandBehaviorContainer();
        lock (Instances)
        {
            Instances.Add(this);
        }
    }
#else
    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    public DapperContext(IProviderFactory factory)
    {
        _configuration = null;
        Factory = factory;
        CommandBehaviorContainer = new CommandBehaviorContainer();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="configuration">The configuration.</param>
    /// <param name="factory">The factory.</param>
    public DapperContext(IProviderFactory factory, IConfiguration? configuration)
    {
        _configuration = configuration;
        Factory = factory;
        CommandBehaviorContainer = new CommandBehaviorContainer();
    }
#endif

    public event EventHandler<ConnectionStringEventArgs>? PatchConnectionString;

    /// <summary>
    ///     Gets or sets the connection string to read.
    /// </summary>
    /// <value>The connection string to read.</value>
    public string ConnectionStringToRead { get; set; } = "ConnectionString";

    /// <summary>
    ///     Gets the factory.
    /// </summary>
    /// <value>The factory.</value>
    public IProviderFactory Factory { get; }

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
        var connectionString = _configuration?.GetConnectionString(connectionStringName);
        var connectionStringEventArgs = new ConnectionStringEventArgs(connectionString ?? string.Empty);
        PatchConnectionString?.Invoke(this, connectionStringEventArgs);
        connectionString = connectionStringEventArgs.ConnectionString;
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

    internal CommandBehaviorContainer CommandBehaviorContainer { get; }

    public Dictionary<string, List<Tuple>> Connections => CommandBehaviorContainer.Connections;

    public void Dispose()
    {
        CommandBehaviorContainer.Dispose();
        lock (Instances)
        {
            Instances.Remove(this);
        }

        GC.SuppressFinalize(this);
    }

    ~DapperContext()
    {
        Dispose();
    }
}