using DapperLibrary.DbContexts;
using DapperLibrary.Docker.Model;
using DotNet.Testcontainers.Containers;
using System;
using System.Diagnostics;

namespace DapperLibrary.Docker.Containers.BaseClasses;

public abstract class SqlDockerContainers<TDockerSqlBuilder> : IDatabaseDockerContainer
    where TDockerSqlBuilder : ISqlBuilder
{
    protected abstract Func<ISqlBuilder> CreateBuilder { get; }

    protected abstract Func<string, IDapperContext> CreateDapperContext { get; }

    public abstract string DockerImage { get; set; }

    public (IDapperContext Context, IDatabaseContainer DockerContainer)
        GetDapperContextUsingDockerContainer(IDatabaseContainer? container = null)
    {
        DisposeSqlDockerContainer(container);

        var builder = CreateBuilder.Invoke()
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
        var databaseContainer = builder.Build();

        databaseContainer.StartAsync().GetAwaiter().GetResult();
        container = databaseContainer;

        var connectionString = databaseContainer.GetConnectionString();

        var context = CreateDapperContext.Invoke(connectionString);
        context.Disposed += (sender, e) =>
        {
            DisposeSqlDockerContainer(container);
        };
        return (context, container);
    }

    public (IDapperContext? Context, IDatabaseContainer? DockerContainer)
        UseDockerContainer(IDatabaseContainer? databaseContainer)
    {
        if (!DockerRun.Instance.IsRunning())
        {
            return (null, databaseContainer);
        }

        IDapperContext? dapperContext = null;
        try
        {
            (dapperContext, databaseContainer) = GetDapperContextUsingDockerContainer(databaseContainer);
            dapperContext.Disposed += (s, e) => { DisposeSqlDockerContainer(databaseContainer); };
        }
        catch (Exception e)
        {
            LoggerFactoryContainer.Instance.LoggerFactory.Error(e);
        }

        return (dapperContext, databaseContainer);
    }

    private void DisposeSqlDockerContainer(IDatabaseContainer? databaseContainer)
    {
        if (databaseContainer != null)
        {
            databaseContainer.StopAsync().GetAwaiter().GetResult();
            databaseContainer.DisposeAsync().AsTask().GetAwaiter().GetResult();
            databaseContainer = null;
        }
    }
}