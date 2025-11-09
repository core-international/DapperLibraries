using System.Reflection;
using DapperLibrary.Docker.Containers;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Docker.Tests;

[Collection("Non-Parallel Collection")]
public class MsSqlContainersTests
{
    [Fact]
    public async Task TestRestoreDatabase()
    {
        if (!await DockerRun.Instance.IsRunningAsync())
        {
            return;
        }
        // Prepare
        var databaseToRestorePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!,
            Path.Combine("Resources", "Northwind.bak"));
        var context = MsSqlDockerContainers.Instance.UseDockerContainer(MockedSqlDapperContext.UseDapperContext,
            i => i.GetDapperContext(true)!,
            databaseToRestorePath);

        // Act
        var n = context!.Operations.GetScalar<int>("select count(1) from Orders");

        // Assert
        Assert.True(n > 0);
    }

}