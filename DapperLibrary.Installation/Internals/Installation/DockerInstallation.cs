using System.Diagnostics;

namespace DapperLibrary.Installation;

internal static class DockerInstallation
{

    public static bool IsDockerInstalled()
    {
        var process = new System.Diagnostics.Process();
        process.StartInfo = new ProcessStartInfo
        {
            FileName = "docker",
            Arguments = "--version",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        try
        {
            process.Start();
            process.WaitForExit(2000); // 2 seconds max
            string output = process.StandardOutput.ReadToEnd().Trim();
            string error = process.StandardError.ReadToEnd().Trim();

            return process.ExitCode == 0 && output.Contains("Docker");
        }
        catch
        {
            return false; // e.g. file not found or permission denied
        }
    }

}