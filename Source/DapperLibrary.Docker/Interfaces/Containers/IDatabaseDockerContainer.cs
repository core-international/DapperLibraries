using DapperLibrary.DbContexts;
using DotNet.Testcontainers.Containers;

namespace DapperLibrary.Docker.Containers;

public interface IDatabaseDockerContainer
{
    string DockerImage { get; set; }

    (IDapperContext Context, IDatabaseContainer DockerContainer)
        GetDapperContextUsingDockerContainer(IDatabaseContainer? container=null);

    (IDapperContext? Context, IDatabaseContainer? DockerContainer) 
        UseDockerContainer(IDatabaseContainer? databaseContainer);
}