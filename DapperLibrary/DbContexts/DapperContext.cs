using System.Data;
using DapperLibrary.Interfaces;
using Microsoft.Extensions.Configuration;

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
    public IDbConnection CreateConnection(string connectionStringName)
    {
        var dbConnection = Factory.CreateConnection();
        var connectionString = _configuration.GetConnectionString(connectionStringName);
        if (dbConnection != null)
        {
            dbConnection.ConnectionString = connectionString;
        }

        return dbConnection!;
    }
}