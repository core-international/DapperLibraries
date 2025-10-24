
#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif

namespace DapperLibrary.Data;

public class GenericConnectionModel
{
    private GenericConnectionModel()
    {

    }

    public static GenericConnectionModel Instance { get; } = new GenericConnectionModel();

    public ConnectionStringSettings CreateInstance() => new ConnectionStringSettings();

    public ConnectionStringSettings CreateInstance(string name, string connectionString, string providerName) => new ConnectionStringSettings(name, connectionString, providerName);

    public ConnectionStringSettings CreateInstance(string name, string connectionString) => new ConnectionStringSettings(name, connectionString);

}