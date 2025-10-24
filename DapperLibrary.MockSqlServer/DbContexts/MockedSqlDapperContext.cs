using ConfigurationLibrary.Arguments;
using DapperLibrary.DbContexts;
using DapperLibrary.SqlServer.DbContexts;
using System.Diagnostics;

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

    public new static IDapperContext GetInstance(ILogger? logger)
    {
        return SqlDapperContext.GetInstance(logger);
    }

    public new static IDapperContext GetInstance(ILogger? logger, string? path)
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

#if NET5_0_OR_GREATER
    public static IDapperContext UseTestContainerMsSql(string? databaseToRestorePath = null)
    {
        var booleanFromArgument = ArgumentGetter.Instance.BooleanFromArguments["UseDocker"];
        ArgumentGetter.Instance.BooleanFromArguments["UseDocker"] = true;
        DatabaseToRestorePath = databaseToRestorePath ?? string.Empty;
        var dapperContext = GetInstance();
        ArgumentGetter.Instance.BooleanFromArguments["UseDocker"] = booleanFromArgument;
        return dapperContext;
    }
#endif

    public new static ContextCreator Use()
    {
        return SqlDapperContext.Use();
    }

    public new static ContextCreator UseOnce()
    {
        return SqlDapperContext.UseOnce();
    }
}