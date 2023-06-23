#nullable enable
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.Internals.SqlServer;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.MockSqlServer.DbContexts;

public static class MockedSqlDapperContext
{
    public static DapperContext GetInstance(ILogger? logger)
    {
        return new LocalDbEnsurerInternal(logger).EnsureLocalDb();
    }

    public static DapperContext GetInstance(ILogger? logger, string path)
    {
        return new LocalDbEnsurerInternal(logger).EnsureLocalDb(path);
    }

    public static DapperContext GetInstance()
    {
        return new LocalDbEnsurerInternal(null).EnsureLocalDb();
    }

    public static DapperContext GetInstance(string path)
    {
        return new LocalDbEnsurerInternal(null).EnsureLocalDb(path);
    }
}