#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConnectionModelAlias = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;
#endif

namespace DapperLibrary.Data;

public class GenericConnectionModel
{
    private GenericConnectionModel()
    {

    }

    public static GenericConnectionModel Instance { get; } = new GenericConnectionModel();

    public ConnectionModelAlias CreateInstance() => new ConnectionModelAlias();

    public ConnectionModelAlias CreateInstance(string name, string connectionString, string providerName) => new ConnectionModelAlias(name, connectionString, providerName);

    public ConnectionModelAlias CreateInstance(string name, string connectionString) => new ConnectionModelAlias(name, connectionString);

}