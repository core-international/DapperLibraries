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
        // On macOS the command-line tools may not be on the PATH of a program started before they were linked.
        return IsInstalled("docker") || RuntimeInformation.IsOSPlatform(OSPlatform.OSX) &&
            IsInstalled("/Applications/Docker.app/Contents/Resources/bin/docker");
    }

    private static bool IsInstalled(string fileName)
    {
        var process = new Process();
        process.StartInfo = new ProcessStartInfo
        {
            FileName = fileName,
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
        Console.WriteLine(@"Installing Docker on Linux (requires root or sudo privileges)...");

        return RunScript(DockerInstallScripts.Linux);
    }

    // -------------------- macOS --------------------
    private bool InstallDockerOnMac()
    {
        Console.WriteLine(@"Installing Docker Desktop on macOS (requires root or sudo privileges)...");

        return RunScript(DockerInstallScripts.MacOs);
    }

    // -------------------- Windows --------------------
    private bool InstallDockerOnWindows()
    {
        Console.WriteLine(@"Installing Docker on Windows...");

        var dockerUrl = GetWindowsInstallerUrl(RuntimeInformation.OSArchitecture);
        if (dockerUrl == null)
        {
            Console.WriteLine(@"Docker Desktop is available for AMD64 and ARM64 only.");
            return false;
        }

        // Check if running as admin
#if NET6_0_OR_GREATER
        if (!IsRunningAsAdministrator())
        {
            Console.WriteLine(@"Please run this program as Administrator to install Docker Desktop.");
            return false;
        }
#endif

        var installerPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), 
            "DockerDesktopInstaller.exe");

        try
        {
            Console.WriteLine(@"⬇️ Downloading Docker Desktop installer...");
            BlockingTask.Run(() => DownloadFileAsync(dockerUrl, installerPath));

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

    internal static string? GetWindowsInstallerUrl(Architecture architecture)
    {
        var name = architecture switch
        {
            Architecture.X64 => "amd64",
            Architecture.Arm64 => "arm64",
            _ => null
        };
        return name == null ? null : $"https://desktop.docker.com/win/main/{name}/Docker%20Desktop%20Installer.exe";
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

    private static bool RunScript(string script)
    {
        var installed = ShellScript.Run(script);
        Console.WriteLine(installed
            ? @"Docker installation complete."
            : @"Failed to install Docker. See https://docs.docker.com/get-started/get-docker/");
        return installed;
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
