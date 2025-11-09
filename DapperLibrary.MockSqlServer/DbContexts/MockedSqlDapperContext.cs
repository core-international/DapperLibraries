#if NET6_0_OR_GREATER
using System;
using System.Diagnostics;
using DapperLibrary.Installation;
#endif
using DapperLibrary.Creation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Use;
using ILogger = System.Diagnostics.ILogger;

namespace DapperLibrary.MockSqlServer.DbContexts;

public class MockedSqlDapperContext : MockedSqlDapperContext<SqlDapperContext>
{
    protected internal MockedSqlDapperContext()
    {
    }

    public static IUseDockerDapperContext UseDapperContext { get; } = new MockedSqlUseDapperContext();

    public new static bool ReuseDb
    {
        get => ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.ReuseDb;
        set => ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.ReuseDb = value;
    }

    public new static string? ReusedFileName
    {
        get => ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.ReusedFileName;
        set => ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.ReusedFileName = value;
    }

    public new static bool UseMaster
    {
        get => ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.UseMaster;
        set => ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.UseMaster = value;
    }

    public new static IDapperContext? GetInstance(ILogger? logger)
    {
        return ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.GetInstance(logger);
    }

    public new static IDapperContext? GetInstance(ILogger? logger, string? path)
    {
        return ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.GetInstance(logger, path);
    }

    public new static IDapperContext? GetInstance()
    {
        return ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.GetInstance();
    }

    public new static IDapperContext? GetInstance(string? path)
    {
        return ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.GetInstance(path);
    }

    public new static IContextCreator Use()
    {
        return ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.Use();
    }

    public new static IContextCreator UseOnce()
    {
        return ((MockedSqlUseDapperContext)UseDapperContext).SqlDapperContext.UseOnce();
    }
}