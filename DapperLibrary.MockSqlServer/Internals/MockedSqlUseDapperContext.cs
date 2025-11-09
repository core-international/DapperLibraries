using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Use;

namespace DapperLibrary.MockSqlServer;

internal class MockedSqlUseDapperContext: IUseDockerDapperContext
{
    public MockedSqlDapperContext<SqlDapperContext> SqlDapperContext { get; } = new();

    public IDapperContext? GetDapperContext(bool useDocker)
    {
        SqlDapperContext.UseDocker = useDocker;
        return SqlDapperContext.GetInstance();
    }

}