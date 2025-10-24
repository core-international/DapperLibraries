
#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using Configuration_ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using Configuration_ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif

namespace DapperLibrary.Configuration;

public interface IConnectionStringHelper
{
    Configuration_ConnectionStringSettings this[string connectionStringName] { get; }
    Configuration_ConnectionStringSettings Current { get; }
}