using System;
using System.IO;
using DapperLibrary.Logging;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.MockSqlServer.SqlServer;
using System.Threading.Tasks;
using DapperLibrary.Creation;
using DapperLibrary.Factory;
#if NET6_0_OR_GREATER
using DapperLibrary.Docker.Containers;
using DotNet.Testcontainers.Containers;
#endif
using DapperLibrary.SqlServer.DbContexts;
using ILogger = System.Diagnostics.ILogger;

namespace DapperLibrary.MockSqlServer.DbContexts;

public class MockedSqlDapperContext<TSqlDapperContext>
#if NET6_0_OR_GREATER
    : IDisposable, IAsyncDisposable
#endif
    where TSqlDapperContext : SqlDapperContext, new()
{
    public string? ReusedFileName { get; internal set; }

    public bool ReuseDb
    {
        get;
        set
        {
            IDapperContext? dapperContext = null;
            if (!value)
            {
                dapperContext = GetInstance();
            }

            field = value;
            if (dapperContext != null)
            {
                dapperContext.Dispose();

#if NET6_0_OR_GREATER
                // Here, If I'm using Testcontainers.MsSql, please release the docker container
                if (msSqlTestContainer != null)
                {
                    msSqlTestContainer.StopAsync().GetAwaiter().GetResult();
                    msSqlTestContainer.DisposeAsync().AsTask().GetAwaiter().GetResult();
                    msSqlTestContainer = null;
                }
#endif
                ReusedFileName = null;
            }
        }
    } = true;

    public bool UseMaster { get; set; } = true;

    public bool UseDocker { get; set; }

#if NET6_0_OR_GREATER
    private IDatabaseContainer? msSqlTestContainer;
#endif

    public IDapperContext? GetInstance(ILogger? logger)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(logger).EnsureLocalDb(UseDocker);
#if NET6_0_OR_GREATER
        if (context == null)
        {
            (context, msSqlTestContainer) = MsSqlDockerContainers.Instance.UseDockerContainer(msSqlTestContainer);
        }
#endif
        if (!string.IsNullOrEmpty(DbPathName))
        {
            ((DapperContext?)context)?.DbPathName = DbPathName;
        }
        context?.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context?.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }

    public IDapperContext? GetInstance(ILogger? logger, string? path)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(logger).EnsureLocalDb(path, UseDocker);
#if NET6_0_OR_GREATER
        if (context == null)
        {
            (context, msSqlTestContainer) = MsSqlDockerContainers.Instance.UseDockerContainer(msSqlTestContainer);
        }
#endif

        if (!string.IsNullOrEmpty(DbPathName))
        {
            ((DapperContext?)context)?.DbPathName = DbPathName;
        }
        context?.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context?.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }

    public IDapperContext? GetInstance()
    {
        IDapperContext? context;
        string? DbPathName;
        if (!UseMaster)
        {
            if (string.IsNullOrEmpty(ReusedFileName))
            {
                ReusedFileName = GetTempFileNameWithExtension(".mdb");
            }

            (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(
                    new DapperLogger(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())
                ).EnsureLocalDb(ReusedFileName, UseDocker);
        }
        else
        {
            (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(
                    new DapperLogger(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())
                ).EnsureLocalDb(null, UseDocker);
        }
#if NET6_0_OR_GREATER
        if (context == null)
        {
            (context, msSqlTestContainer) = MsSqlDockerContainers.Instance.UseDockerContainer(msSqlTestContainer);
        }
#endif
        if (!string.IsNullOrEmpty(DbPathName))
        {
            ((DapperContext?)context)?.DbPathName = DbPathName;
        }
        context?.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context?.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }

    public IDapperContext? GetInstance(string? path)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(
                new DapperLogger(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())
            ).EnsureLocalDb(path, UseDocker);
#if NET6_0_OR_GREATER
        if (context == null)
        {
            (context, msSqlTestContainer) = MsSqlDockerContainers.Instance.UseDockerContainer(msSqlTestContainer);
        }
#endif
        if (!string.IsNullOrEmpty(DbPathName))
        {
            ((DapperContext?)context)?.DbPathName = DbPathName;
        }
        context?.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context?.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }

    public IContextCreator Use()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = new ContextCreator(((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator);
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator!.CreateContext = _ =>
        {
            var dapperContext = GetInstance();
            ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator!.RaiseContextCreated(dapperContext);
            if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
            {
                ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
            }

            return dapperContext;
        };
        return ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator!;
    }

    public IContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    private void ContextCreator_ContextCreated(object? sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            e.Value.Disposed += new DisposedHandler((ContextCreator?)sender).Value_Disposed;
        }
    }

    private string GetTempFileNameWithExtension(string extension)
    {
        // Get a temporary file name with a unique name and no extension
        var tempFileName = Path.GetTempFileName();

        // Change the extension to '.mdb'
        var tempFileNameWithExtension = Path.ChangeExtension(tempFileName, extension);

        return tempFileNameWithExtension;
    }

#if NET6_0_OR_GREATER
    public async ValueTask DisposeAsync()
    {
        // Here, If I'm using Testcontainers.MsSql, please release the docker container
        if (msSqlTestContainer != null)
        {
            await msSqlTestContainer.StopAsync();
            await msSqlTestContainer.DisposeAsync();
            msSqlTestContainer = null;
        }
    }

    public void Dispose()
    {
        Task.Run(async () => await DisposeAsync());
    }

    ~MockedSqlDapperContext()
    {
        Dispose();
    }
#endif
}