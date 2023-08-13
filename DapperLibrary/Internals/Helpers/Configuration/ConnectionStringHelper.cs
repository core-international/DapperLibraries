#if NET35 || NET40 || NET45 || NET461
extern alias ms;
#endif

#if NET35 || NET40 || NET45 || NET461
using ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Helpers;

internal class ConnectionStringHelper : IConnectionStringHelper
{
    private readonly DapperContext _dapperContext;

    public ConnectionStringHelper(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public ConnectionStringSettings this[string connectionStringName] =>
        new(connectionStringName, _dapperContext.GetConnectionString(connectionStringName),
            _dapperContext._model?.ProviderName);

    public ConnectionStringSettings Current =>
        new(DapperContext.DefaultConnectionStringToRead, _dapperContext.GetConnectionString(),
            _dapperContext._model?.ProviderName);
}