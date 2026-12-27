using System.Diagnostics;
using System.Threading.Tasks;

namespace DapperLibrary.Docker;

public class DockerImage : IDockerImage
{
    private DockerImage()
    {
        
    }

    public static IDockerImage Instance { get; } = new DockerImage();

    public bool Exists(string imageName)
    {
        return Task.Run(() => ExistsAsync(imageName)).GetAwaiter().GetResult();
    }

    public async Task<bool> ExistsAsync(string imageName)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "docker",
            Arguments = $"image inspect {imageName}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        process.Start();

        await process.WaitForExitAsync().ConfigureAwait(false);

        return process.ExitCode == 0;
    }
}