using System;
using System.Diagnostics;

namespace DapperLibrary.Docker;

internal static class ShellScript
{
    /// <summary>Runs a script with <c>/bin/sh</c>, echoing its output; true when it exits with 0.</summary>
    public static bool Run(string script)
    {
        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = "/bin/sh",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            process.OutputDataReceived += (_, e) => WriteLine(e.Data);
            // Not a failure in itself: installers report their progress there.
            process.ErrorDataReceived += (_, e) => WriteLine(e.Data);
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            // Compiled from a checkout with Windows line endings, the script carries them, and the shell rejects them.
            process.StandardInput.Write(script.Replace("\r", string.Empty));
            process.StandardInput.Close();
            process.WaitForExit();

            return process.ExitCode == 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"Error running shell script: " + ex.Message);
            return false;
        }
    }

    private static void WriteLine(string? line)
    {
        if (line != null)
        {
            Console.WriteLine(line);
        }
    }
}
