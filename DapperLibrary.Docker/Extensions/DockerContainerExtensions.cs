using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using DotNet.Testcontainers.Containers;

namespace DapperLibrary.Docker;

public static class DockerContainerExtensions
{
    public static async Task<string> CopyFileIntoContainerUsingDockerCopy(this DockerContainer container,
        string localBackupPath)
    {
        var containerId = GetContainerId(container);
        var containerBackupDir = "/var/opt/mssql/backup";
        var containerBackupPath = $"{containerBackupDir}/{Path.GetFileName(localBackupPath)}";

        // Ensure the container backup dir exists (exec mkdir -p)
        // Using docker exec to create the folder
        var (output, err) = await RunProcessAsync("docker", $"exec {containerId} mkdir -p {containerBackupDir}");
        if (!string.IsNullOrEmpty(output)) await LoggerFactoryExtensions.InfoAsync(LoggerFactoryContainer.Instance.LoggerFactory, (string?)output);
        if (!string.IsNullOrEmpty(err)) await LoggerFactoryExtensions.ErrorAsync(LoggerFactoryContainer.Instance.LoggerFactory, (string?)err);

        // Use docker cp to copy the local file into the container
        // Syntax: docker cp <src> <containerId>:<dest>
        (output, err) =
            await RunProcessAsync("docker", $"cp \"{localBackupPath}\" {containerId}:\"{containerBackupPath}\"");
        if (!string.IsNullOrEmpty(output))
            await
                LoggerFactoryExtensions.InfoAsync(LoggerFactoryContainer.Instance.LoggerFactory, (string?)output);
        if (!string.IsNullOrEmpty(err))
            await
                LoggerFactoryExtensions.ErrorAsync(LoggerFactoryContainer.Instance.LoggerFactory, (string?)err);
        return containerBackupPath;
    }

    private static string GetContainerId(object container)
    {
        if (container == null) throw new ArgumentNullException(nameof(container));

        var type = container.GetType();
        var propsToTry = new[] { "Id", "ContainerId", "Container", "DockerContainerId" };

        foreach (var name in propsToTry)
        {
            var p = type.GetProperty(name, BindingFlags.Public |
                                           BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (p != null)
            {
                var val = p.GetValue(container);
                if (val != null)
                {
                    return val.ToString()!;
                }
            }
        }

        return container.ToString()!;
    }

    private static async Task<(string stdout, string stderr)> RunProcessAsync(string fileName, string args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var p = Process.Start(psi);
        if (p == null) throw new InvalidOperationException($"Could not start process {fileName}");

        var stdout = await p.StandardOutput.ReadToEndAsync();
        var stderr = await p.StandardError.ReadToEndAsync();

        await p.WaitForExitAsync();

        if (p.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Process {fileName} {args} exited with code {p.ExitCode}. Stdout: {stdout}\nStderr: {stderr}");
        }

        return (stdout, stderr);
    }
}