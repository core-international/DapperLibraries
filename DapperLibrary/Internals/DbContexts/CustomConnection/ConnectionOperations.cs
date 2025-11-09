using DapperLibrary.DbContexts.CustomConnectionOperations;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations: ICustomConnectionOperations
{
    private readonly DapperContext dapperContext;

    public ConnectionOperations(DapperContext dapperContext)
    {
        this.dapperContext = dapperContext;
    }
}