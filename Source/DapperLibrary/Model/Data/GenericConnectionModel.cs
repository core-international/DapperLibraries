
using DapperLibrary.Configuration;

namespace DapperLibrary.Data;

public class GenericConnectionModel
{
    private GenericConnectionModel()
    {

    }

    public static GenericConnectionModel Instance { get; } = new();

    public DapperConnectionStringSettings CreateInstance() => new("ConnectionString",string.Empty);

    public DapperConnectionStringSettings CreateInstance(string name, string connectionString, string providerName) => new(name, connectionString, providerName);

    public DapperConnectionStringSettings CreateInstance(string name, string connectionString) => new(name, connectionString);

}