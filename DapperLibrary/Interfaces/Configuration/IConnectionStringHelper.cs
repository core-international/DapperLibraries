#if NET35 || NET40 || NET45 || NET461
extern alias ms;

using ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif

namespace DapperLibrary.Configuration;

public interface IConnectionStringHelper
{
    ConnectionStringSettings this[string connectionStringName] { get; }
    ConnectionStringSettings Current { get; }
}