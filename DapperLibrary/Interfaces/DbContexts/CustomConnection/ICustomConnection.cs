using DapperLibrary.DbContexts.CustomConnections;

namespace DapperLibrary.DbContexts
{
    public interface ICustomConnection: IDapperOperations
    {
        string ConnectionStringName { get; }
        DapperContext Context { get; }
        ISchema Schema { get; }
    }
}
