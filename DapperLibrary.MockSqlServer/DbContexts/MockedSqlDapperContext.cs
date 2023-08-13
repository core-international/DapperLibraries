using DapperLibrary.DbContexts;
using DapperLibrary.SqlServer.DbContexts;

namespace DapperLibrary.MockSqlServer.DbContexts;

public class MockedSqlDapperContext : MockedSqlDapperContext<SqlDapperContext>
{
    protected MockedSqlDapperContext()
    {
    }

    protected static MockedSqlDapperContext<SqlDapperContext> SqlDapperContext { get; } = new();

    public new static bool ReuseDb
    {
        get => SqlDapperContext.ReuseDb;
        set => SqlDapperContext.ReuseDb = value;
    }

    public new static string? ReusedFileName
    {
        get => SqlDapperContext.ReusedFileName;
        set => SqlDapperContext.ReusedFileName = value;
    }

    public new static bool UseMaster
    {
        get => SqlDapperContext.UseMaster;
        set => SqlDapperContext.UseMaster = value;
    }

    public new static IDapperContext GetInstance(System.Diagnostics.ILogger? logger)
    {
        return SqlDapperContext.GetInstance(logger);
    }

    public new static IDapperContext GetInstance(System.Diagnostics.ILogger? logger, string? path)
    {
        return SqlDapperContext.GetInstance(logger, path);
    }

    public new static IDapperContext GetInstance()
    {
        return SqlDapperContext.GetInstance();
    }

    public new static IDapperContext GetInstance(string? path)
    {
        return SqlDapperContext.GetInstance(path);
    }

    public new static ContextCreator Use()
    {
        return SqlDapperContext.Use();
    }

    public new static ContextCreator UseOnce()
    {
        return SqlDapperContext.UseOnce();
    }
}