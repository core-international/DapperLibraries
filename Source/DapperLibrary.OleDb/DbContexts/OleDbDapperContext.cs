using System.Data.OleDb;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;


namespace DapperLibrary.OleDb.DbContexts;

public class OleDbDapperContext : DapperContext
{
    private static DapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(OleDbCommand).Namespace);
#if NET35 || NET40
    public OleDbDapperContext() : base(new OleDbProviderFactory(), dapperConfigurationManager)
    {
    }
#endif

    public OleDbDapperContext(IConfiguration configuration) : base(new OleDbProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    /// <summary>
    /// Binds the context to one named connection string, as every other provider's context does.
    /// </summary>
    public OleDbDapperContext(DapperConnectionStringSettings? alias) : base(new OleDbProviderFactory(), alias, dapperConfigurationManager)
    {
    }

    /// <summary>
    /// Builds a context around a connection the caller already owns, by way of
    /// <see cref="OleDbConnectionExtension.ToDapperContext" />. The cast never takes ownership: disposing the
    /// context leaves the connection open. Call <c>ToDapperContext(true)</c> when the context
    /// should close it instead.
    /// </summary>
    public static explicit operator OleDbDapperContext(OleDbConnection connection)
    {
#pragma warning disable CS8603
        return connection.ToDapperContext();
#pragma warning restore CS8603
    }
}
