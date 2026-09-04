using DapperLibrary.Docker.Interfaces;
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace DapperLibrary.Docker;

public class DockerInstaller : IDockerInstaller
{
    private DockerInstaller()
    {
        
    }

    public static IDockerInstaller Instance { get; } = new DockerInstaller();

    public bool EnsureIsInstalled()
    {
        if (IsInstalled())
        {
            Console.WriteLine(@"Docker is already installed.");
            return true;
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return InstallDockerOnLinux();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            return InstallDockerOnMac();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return InstallDockerOnWindows();
        Console.WriteLine(@"Unsupported OS. Please install Docker manually.");

        return false;
    }

    public bool IsInstalled()
    {
        var process = new Process();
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
            var output = process.StandardOutput.ReadToEnd().Trim();
            var error = process.StandardError.ReadToEnd().Trim();

            return process.ExitCode == 0 && output.Contains("Docker");
        }
        catch
        {
            return false; // e.g. file not found or permission denied
        }
    }

    // -------------------- Linux --------------------
    private bool InstallDockerOnLinux()
    {
        Console.WriteLine(@"Installing Docker on Linux (requires sudo privileges)...");

        var script = @"
set -e
if ! command -v docker >/dev/null 2>&1; then
  echo 'Installing Docker...'
  curl -fsSL https://get.docker.com -o get-docker.sh
  sudo sh get-docker.sh
  rm -f get-docker.sh
  echo 'Docker installed successfully.'
else
  echo 'Docker is already installed.'
fi
";

        return RunShellScript("/bin/bash", script);
    }

    // -------------------- macOS --------------------
    private bool InstallDockerOnMac()
    {
        Console.WriteLine(@"Docker Desktop must be installed manually on macOS.");
        Console.WriteLine(@"Please download and install it from:");
        Console.WriteLine(@"https://www.docker.com/products/docker-desktop/");
        return false;
    }

    // -------------------- Windows --------------------
    private bool InstallDockerOnWindows()
    {
        Console.WriteLine(@"Installing Docker on Windows...");

        // Check if running as admin
#if NET6_0_OR_GREATER
        if (!IsRunningAsAdministrator())
        {
            Console.WriteLine(@"Please run this program as Administrator to install Docker Desktop.");
            return false;
        }
#endif

        var dockerUrl = "https://desktop.docker.com/win/main/amd64/Docker%20Desktop%20Installer.exe";
        var installerPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), 
            "DockerDesktopInstaller.exe");

        try
        {
            Console.WriteLine(@"⬇️ Downloading Docker Desktop installer...");
            DownloadFileAsync(dockerUrl, installerPath).GetAwaiter().GetResult();

            Console.WriteLine(@"Launching installer...");
            var process = Process.Start(new ProcessStartInfo
            {
                FileName = installerPath,
                Arguments = "install --quiet",
                UseShellExecute = true,
                Verb = "runas" // ensures elevation prompt
            });

            process?.WaitForExit();
            Console.WriteLine(@"Docker installation complete (a reboot may be required).");
            return process?.ExitCode==0;
        }
        catch (Exception ex)
        {
            Console.WriteLine(@$"Failed to install Docker: {ex.Message}");
            return false;
        }
    }

    // -------------------- Helpers --------------------
    private async Task DownloadFileAsync(string url, string filePath)
    {
        using var httpClient = new HttpClient();
#if NET6_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var stream = await httpClient.GetStreamAsync(url);
        await using var fs = System.IO.File.Create(filePath);
#else
        using var stream = await httpClient.GetStreamAsync(url);
        using var fs = System.IO.File.Create(filePath);
#endif
        await stream.CopyToAsync(fs);
    }

    private bool RunShellScript(string shell, string script)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = shell,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process();
            process.StartInfo = psi;
            process.Start();
            process.StandardInput.WriteLine(script);
            process.StandardInput.Close();

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            Console.WriteLine(output);
            if (!string.IsNullOrWhiteSpace(error))
            {
                Console.WriteLine(@"Errors:\n" + error);
                return false;
            }

            return process.ExitCode == 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"Error running shell script: " + ex.Message);
            return false;
        }
    }

#if NET6_0_OR_GREATER
    private bool IsRunningAsAdministrator()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return false;

        var tokenHandle = IntPtr.Zero;
        var adminSid = IntPtr.Zero;
        var tokenInfo = IntPtr.Zero;

        try
        {
            if (!NativeMethods.OpenProcessToken(NativeMethods.GetCurrentProcess(), 
                    NativeMethods.TokenQuery, out tokenHandle))
                return false;

            // Determine buffer size
            NativeMethods.GetTokenInformation(tokenHandle, 
                NativeMethods.TokenGroups, IntPtr.Zero, 
                0, out var length);
            tokenInfo = Marshal.AllocHGlobal(length);

            if (!NativeMethods.GetTokenInformation(tokenHandle, 
                    NativeMethods.TokenGroups, tokenInfo, length, 
                    out _))
                return false;

            // Create the well-known SID for the Administrators group
            var ntAuthority = new NativeMethods.SidIdentifierAuthority { Value = 
                new byte[] { 0, 0, 0, 0, 0, 5 } };
            if (!NativeMethods.AllocateAndInitializeSid(
                    ref ntAuthority,
                    2,
                    32, // SECURITY_BUILTIN_DOMAIN_RID
                    544, // DOMAIN_ALIAS_RID_ADMINS
                    0, 0, 0, 0, 0, 0,
                    out adminSid))
            {
                return false;
            }

            // The TOKEN_GROUPS struct is followed by an array of SID_AND_ATTRIBUTES
            var groupCount = Marshal.ReadInt32(tokenInfo);
            var iter = IntPtr.Add(tokenInfo, 4); // skip GroupCount field
            var sidAndAttrSize = IntPtr.Size * 2;

            for (var i = 0; i < groupCount; i++)
            {
                var sidPtr = Marshal.ReadIntPtr(iter);
                if (NativeMethods.EqualSid(sidPtr, adminSid))
                    return true;
                iter = IntPtr.Add(iter, sidAndAttrSize);
            }

            return false;
        }
        catch
        {
            return false;
        }
        finally
        {
            if (tokenInfo != IntPtr.Zero) Marshal.FreeHGlobal(tokenInfo);
            if (adminSid != IntPtr.Zero) NativeMethods.FreeSid(adminSid);
            if (tokenHandle != IntPtr.Zero) NativeMethods.CloseHandle(tokenHandle);
        }
    }
#endif
}
