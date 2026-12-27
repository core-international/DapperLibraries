using DapperLibrary.Docker.Containers;
using Xunit;

namespace DapperLibrary.Docker.Tests;

public class OracleDockerContainersTests
{
    [Fact]
    public async Task WhenGetDapperContextUsingDockerContainerIsUsed_QuerySucceeds()
    {
        if (!await DockerRun.Instance.IsRunningAsync())
        {
            return;
        }
        var (context, container)=OracleDockerContainers.Instance.GetDapperContextUsingDockerContainer();
        using (context)
        {
            var dateTime = context.Operations.GetScalar<DateTime>("SELECT {0} FROM DUAL", DateTime.Now);
            await container.DisposeAsync();
            Assert.True(dateTime>default(DateTime));
        }
    }
}