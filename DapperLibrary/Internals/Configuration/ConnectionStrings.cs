using DapperLibrary.DbContexts;
using DapperLibrary.Factory;

namespace DapperLibrary.Configuration;

internal class ConnectionStrings : IConnectionStrings
{
    private readonly IDapperContext _dapperContext;

    public ConnectionStrings(IDapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public DapperConnectionStringSettings this[string connectionStringName] =>
        new(connectionStringName, ((DapperContext)_dapperContext).GetConnectionString(connectionStringName),
            ((DapperContext)_dapperContext).ConnectionStringSettings?.ProviderName);

    public DapperConnectionStringSettings Current =>
        new(DapperContextFactory.Instance.DefaultConnectionStringToRead, ((DapperContext)_dapperContext).GetConnectionString(),
            ((DapperContext)_dapperContext).ConnectionStringSettings?.ProviderName);
}