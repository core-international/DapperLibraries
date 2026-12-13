using System.Data.Odbc;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Odbc.DbContexts;

public class OdbcDapperContext : DapperContext
{
    private static DapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(OdbcCommand).Namespace);
#if NET35 || NET40
    public OdbcDapperContext() : base(new OdbcProviderFactory(), dapperConfigurationManager)
    {
    }
#endif

    public OdbcDapperContext(IConfiguration configuration) : base(new OdbcProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    /// <summary>
    /// Binds the context to one named connection string, as every other provider's context does.
    /// </summary>
    public OdbcDapperContext(DapperConnectionStringSettings? alias) : base(new OdbcProviderFactory(), alias, dapperConfigurationManager)
    {
    }

    /// <summary>
    /// Builds a context around a connection the caller already owns, by way of
    /// <see cref="OdbcConnectionExtension.ToDapperContext" />. The cast never takes ownership: disposing the
    /// context leaves the connection open. Call <c>ToDapperContext(true)</c> when the context
    /// should close it instead.
    /// </summary>
    public static explicit operator OdbcDapperContext(OdbcConnection connection)
    {
#pragma warning disable CS8603
        return connection.ToDapperContext();
#pragma warning restore CS8603
    }
}
