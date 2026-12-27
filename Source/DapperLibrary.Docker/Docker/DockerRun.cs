using System;
using System.Threading.Tasks;
using Docker.DotNet;

namespace DapperLibrary.Docker;

public class DockerRun : IDockerRun
{
    private DockerRun()
    {
        
    }

    public static IDockerRun Instance { get; } = new DockerRun();

    public bool IsRunning()
    {
        return IsRunningAsync().Result;
    }

    public async Task<bool> IsRunningAsync()
    {
        try
        {
            DockerClient client;

            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                client = new DockerClientConfiguration(
                    new Uri("npipe://./pipe/docker_engine")).CreateClient();
            }
            else
            {
                client = new DockerClientConfiguration(
                    new Uri("unix:///var/run/docker.sock")).CreateClient();
            }

            var version = await client.System.GetVersionAsync().ConfigureAwait(false);
            return version != null;
        }
        catch
        {
            return false;
        }
    }
}