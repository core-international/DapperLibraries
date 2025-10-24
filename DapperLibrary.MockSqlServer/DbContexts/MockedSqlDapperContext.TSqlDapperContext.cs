#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using CoreLibrary.Logging;
using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;
using DapperLibrary.MockSqlServer.SqlServer;
#if NET5_0_OR_GREATER
using DapperLibrary.MockSqlServer.Docker;
using DapperLibrary.MockSqlServer.SqlServer;
#endif
using DapperLibrary.SqlServer;
using DapperLibrary.SqlServer.DbContexts;
using ILogger = System.Diagnostics.ILogger;

namespace DapperLibrary.MockSqlServer.DbContexts;

public class MockedSqlDapperContext<TSqlDapperContext>
#if NET5_0_OR_GREATER
    : IDisposable, IAsyncDisposable
#endif
    where TSqlDapperContext : SqlDapperContext, new()
{
    private bool reuseDb = true;

    public string? ReusedFileName { get; internal set; }

    public bool ReuseDb
    {
        get => reuseDb;
        set
        {
            IDapperContext? dapperContext = null;
            if (!value)
            {
                dapperContext = GetInstance();
            }

            reuseDb = value;
            if (dapperContext != null)
            {
                dapperContext.Dispose();

#if NET5_0_OR_GREATER
                // Here, If I'm using Testcontainers.MsSql, please release the docker container
                if (testcontainer != null)
                {
                    testcontainer.StopAsync().GetAwaiter().GetResult();
                    testcontainer.DisposeAsync().AsTask().GetAwaiter().GetResult();
                    testcontainer = null;
                }
#endif
                ReusedFileName = null;
            }
        }
    }

    public bool UseMaster { get; set; } = true;

    public IDapperContext GetInstance(ILogger? logger)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(logger).EnsureLocalDb();
        if (context == null)
        {
            context = GetDapperContextUsingTestcontainersMsSql();
        }
        if (!string.IsNullOrEmpty(DbPathName))
        {
            context.DbPathName = DbPathName;
        }
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    public IDapperContext GetInstance(ILogger? logger, string? path)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(logger).EnsureLocalDb(path);
        if (context == null)
        {
            context = GetDapperContextUsingTestcontainersMsSql();
        }

        if (!string.IsNullOrEmpty(DbPathName))
        {
            context.DbPathName = DbPathName;
        }
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    private IDapperContext GetDapperContextUsingTestcontainersMsSql()
    {
#if NET5_0_OR_GREATER
        // Here, If I'm using Testcontainers.MsSql, please release the docker container
        if (testcontainer != null)
        {
            testcontainer.StopAsync().GetAwaiter().GetResult();
            testcontainer.DisposeAsync().AsTask().GetAwaiter().GetResult();
            testcontainer = null;
        }

        // Using Testcontainers.MsSql
        var containerBuilder = new Testcontainers.MsSql.MsSqlBuilder()
            .WithPassword(SqlServerPassword)
            .WithImage(SqlServerDockerImage)
            .Build();

        containerBuilder.StartAsync().GetAwaiter().GetResult();
        testcontainer = containerBuilder;

        string connectionString = containerBuilder.GetConnectionString();

        var context = new SqlDapperContext(
            new ConnectionStringSettings(
                "Testcontainers.MsSql",
                connectionString,
                new SqlProviderFactory().ClientFactory.GetType().Namespace));
        if (!string.IsNullOrEmpty(DatabaseToRestorePath))
        {
            var runAsync = context.Runner.ExecuteAsync(() => testcontainer.RestoreDatabaseFromBackupAsync(context, DatabaseToRestorePath));
            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        }
        return context;
#else
        return null;
#endif
    }

#if NET5_0_OR_GREATER
    private Testcontainers.MsSql.MsSqlContainer? testcontainer;
    public static string DatabaseToRestorePath { get; set; } = string.Empty;
    public static string SqlServerPassword { get; set; } = "yourStrong(!)Password";
    public static string SqlServerDockerImage { get; set; } = "mcr.microsoft.com/mssql/server:2022-latest";

#endif

    public IDapperContext GetInstance()
    {
        IDapperContext? context;
        string? DbPathName;
        if (!UseMaster)
        {
            if (string.IsNullOrEmpty(ReusedFileName))
            {
                ReusedFileName = GetTempFileNameWithExtension(".mdb");
            }

            (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>().EnsureLocalDb(ReusedFileName);
        }
        else
        {
            (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>().EnsureLocalDb(null);
        }
        if (context == null)
        {
            context = GetDapperContextUsingTestcontainersMsSql();
        }
        if (!string.IsNullOrEmpty(DbPathName))
        {
            context.DbPathName = DbPathName;
        }
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    public IDapperContext GetInstance(string? path)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>().EnsureLocalDb(path);
        if (context == null)
        {
            context = GetDapperContextUsingTestcontainersMsSql();
        }
        if (!string.IsNullOrEmpty(DbPathName))
        {
            context.DbPathName = DbPathName;
        }
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    public ContextCreator Use()
    {
        DapperContext.ContextCreator = new ContextCreator(DapperContext.ContextCreator);
        DapperContext.ContextCreator.CreateContext = _ =>
        {
            var dapperContext = GetInstance();
            DapperContext.ContextCreator.RaiseContextCreated(dapperContext);
            return dapperContext;
        };
        return DapperContext.ContextCreator;
    }

    public ContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    private void ContextCreator_ContextCreated(object sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            e.Value.Disposed += new DisposedHelper((ContextCreator)sender).Value_Disposed;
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

#if NET5_0_OR_GREATER
    public async ValueTask DisposeAsync()
    {
        // Here, If I'm using Testcontainers.MsSql, please release the docker container
        if (testcontainer != null)
        {
            await testcontainer.StopAsync();
            await testcontainer.DisposeAsync();
            testcontainer = null;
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