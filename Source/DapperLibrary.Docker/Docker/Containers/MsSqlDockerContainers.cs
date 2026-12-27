using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Docker.Model;
using DapperLibrary.Factory;
using DapperLibrary.SqlServer;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Use;
using DotNet.Testcontainers.Containers;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using Testcontainers.MsSql;

namespace DapperLibrary.Docker.Containers;

public class MsSqlDockerContainers : IDatabaseDockerContainer
{
    private MsSqlDockerContainers()
    {

    }

    public static MsSqlDockerContainers Instance { get; } = new MsSqlDockerContainers();

    public string DockerImage { get; set; } = "mcr.microsoft.com/mssql/server:2022-latest";

    public IDapperContext? UseDockerContainer(IUseDockerDapperContext useDapperContext,
        Func<IUseDockerDapperContext, IDapperContext> getContext, string? databaseToRestorePath = null)
    {
        if (!DockerRun.Instance.IsRunning())
        {
            return null;
        }

        DockerDapperContextState.DatabaseToRestorePath = databaseToRestorePath ?? string.Empty;
        IDapperContext? dapperContext = null;
        try
        {
            dapperContext = getContext.Invoke(useDapperContext);
        }
        catch (Exception e)
        {
            LoggerFactoryContainer.Instance.LoggerFactory.Error(e);
        }
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
        {
            ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
        }

        return dapperContext;
    }

    public (IDapperContext Context, IDatabaseContainer DockerContainer) GetDapperContextUsingDockerContainer(
        IDatabaseContainer? container = null)
    {
        if (container != null)
        {
            container.StopAsync().GetAwaiter().GetResult();
            container.DisposeAsync().AsTask().GetAwaiter().GetResult();
            container = null;
        }

        var builder = new MsSqlBuilder()
            .WithPassword(MockedDbDapperContextState.DatabasePassword);
        if (!string.IsNullOrEmpty(DockerImage))
        {
            if (!DapperLibrary.Docker.DockerImage.Instance.Exists(DockerImage))
            {
                var process = Process.Start("docker", $"pull {DockerImage}");
                process.WaitForExit();
                builder = builder.WithImage(DockerImage);
            }
        }
        var containerBuilder = builder.Build();

        containerBuilder.StartAsync().GetAwaiter().GetResult();
        container = containerBuilder;

        var connectionString = containerBuilder.GetConnectionString();

        var context = new SqlDapperContext(
            new DapperConnectionStringSettings(
                "Testcontainers.MsSql",
                connectionString,
                new SqlProviderFactory().ClientFactory.GetType().Namespace!));

        Task Fulc() =>
            ((MsSqlContainer)container)?.RestoreDatabaseFromBackupAsync(context,
                DockerDapperContextState.DatabaseToRestorePath) ?? Task.CompletedTask;

        if (!string.IsNullOrEmpty(DockerDapperContextState.DatabaseToRestorePath))
        {
            // Off the caller's synchronization context, whose thread is blocked by the wait below.
            var runAsync = context.Runner.ExecuteAsync(() => Task.Run(Fulc));
            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        }

        context.Disposed += (o, args) =>
        {
            if (container != null)
            {
                container.StopAsync().GetAwaiter().GetResult();
                container.DisposeAsync().AsTask().GetAwaiter().GetResult();
                container = null;
            }
        };
        return (context, container);
    }

    public (IDapperContext? Context, IDatabaseContainer? DockerContainer) UseDockerContainer(
        IDatabaseContainer? databaseContainer)
    {
        return GetDapperContextUsingDockerContainer(databaseContainer);
    }
}