using DapperLibrary.Docker.Containers;
using Xunit;

namespace DapperLibrary.Docker.Tests;

public class FirebirdDockerContainersTests
{
    [Fact]
    public async Task WhenGetDapperContextUsingDockerContainerIsUsed_QuerySucceeds()
    {
        if (!await DockerRun.Instance.IsRunningAsync())
        {
            return;
        }
        var (context, container)=FirebirdDockerContainers.Instance.GetDapperContextUsingDockerContainer();
        using (context)
        {
            var dateTime = context.Operations.GetScalar<DateTime>("SELECT CAST({0} AS TIMESTAMP) FROM RDB$DATABASE", DateTime.Now);
            await container.DisposeAsync();
            Assert.True(dateTime>default(DateTime));
        }
    }
}