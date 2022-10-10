using System;
using System.Data;
#if NET35 || NET40
using DapperLibrary.Configuration;
#else
using Microsoft.Extensions.Configuration;
#endif
using System.Data.Common;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;

namespace DapperLibrary.DbContexts;

/// <summary>
///     DapperContext class.
/// </summary>
public class DapperContext
{
    /// <summary>
    ///     The configuration
    /// </summary>
    private readonly IConfiguration _configuration;

#if NET35 || NET40
    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    public DapperContext(IProviderFactory factory)
    {
        _configuration = new NetConfiguration();
        Factory = factory;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DapperContext"/> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="configuration">The configuration.</param>
    public DapperContext(IProviderFactory factory, IConfiguration configuration)
    {
        _configuration = configuration;
        Factory = factory;
    }
#else
    /// <summary>
    ///     Initializes a new instance of the <see cref="DapperContext" /> class.
    /// </summary>
    /// <param name="configuration">The configuration.</param>
    /// <param name="factory">The factory.</param>
    public DapperContext(IConfiguration configuration, IProviderFactory factory)
    {
        _configuration = configuration;
        Factory = factory;
    }
#endif

    public event EventHandler<ConnectionStringEventArgs>? PatchConnectionString;

    /// <summary>
    /// Gets or sets the connection string to read.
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
        var dbConnection = Factory.CreateConnection();
        var connectionString = _configuration.GetConnectionString(connectionStringName);
        var connectionStringEventArgs = new ConnectionStringEventArgs(connectionString);
        PatchConnectionString?.Invoke(this, connectionStringEventArgs);
        connectionString = connectionStringEventArgs.ConnectionString;
        if (dbConnection != null)
        {
            dbConnection.ConnectionString = connectionString;
        }

        return dbConnection!;
    }
}