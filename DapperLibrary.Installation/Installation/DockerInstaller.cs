#if NET5_0_OR_GREATER

using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DapperLibrary.Installation;

public static class DockerInstaller
{
    public static bool EnsureDockerInstalled()
    {
        if (DockerInstallation.IsDockerInstalled())
        {
            System.Console.WriteLine("Docker is already installed.");
            return true;
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return InstallDockerOnLinux();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            return InstallDockerOnMac();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return InstallDockerOnWindows();
        System.Console.WriteLine("Unsupported OS. Please install Docker manually.");

        return false;
    }

    // -------------------- Linux --------------------
    private static bool InstallDockerOnLinux()
    {
        System.Console.WriteLine("Installing Docker on Linux (requires sudo privileges)...");

        string script = @"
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
    private static bool InstallDockerOnMac()
    {
        System.Console.WriteLine("Docker Desktop must be installed manually on macOS.");
        System.Console.WriteLine("Please download and install it from:");
        System.Console.WriteLine("https://www.docker.com/products/docker-desktop/");
        return false;
    }

    // -------------------- Windows --------------------
    private static bool InstallDockerOnWindows()
    {
        System.Console.WriteLine("Installing Docker on Windows...");

        // Check if running as admin
        if (!IsRunningAsAdministrator())
        {
            System.Console.WriteLine("Please run this program as Administrator to install Docker Desktop.");
            return false;
        }

        string dockerUrl = "https://desktop.docker.com/win/main/amd64/Docker%20Desktop%20Installer.exe";
        string installerPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "DockerDesktopInstaller.exe");

        try
        {
            System.Console.WriteLine("⬇️ Downloading Docker Desktop installer...");
            using (var client = new System.Net.WebClient())
            {
                client.DownloadFile(dockerUrl, installerPath);
            }

            System.Console.WriteLine("Launching installer...");
            var process = System.Diagnostics.Process.Start(new ProcessStartInfo
            {
                FileName = installerPath,
                Arguments = "install --quiet",
                UseShellExecute = true,
                Verb = "runas" // ensures elevation prompt
            });

            process?.WaitForExit();
            System.Console.WriteLine("Docker installation complete (a reboot may be required).");
            return process?.ExitCode==0;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Failed to install Docker: {ex.Message}");
            return false;
        }
    }

    // -------------------- Helpers --------------------
    private static bool RunShellScript(string shell, string script)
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

            using var process = new System.Diagnostics.Process();
            process.StartInfo = psi;
            process.Start();
            process.StandardInput.WriteLine(script);
            process.StandardInput.Close();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            System.Console.WriteLine(output);
            if (!string.IsNullOrWhiteSpace(error))
            {
                System.Console.WriteLine("Errors:\n" + error);
                return false;
            }

            return process.ExitCode == 0;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error running shell script: " + ex.Message);
            return false;
        }
    }

    private static bool IsRunningAsAdministrator()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return false;

        IntPtr tokenHandle = IntPtr.Zero;
        IntPtr adminSid = IntPtr.Zero;
        IntPtr tokenInfo = IntPtr.Zero;

        try
        {
            if (!NativeMethods.OpenProcessToken(NativeMethods.GetCurrentProcess(), NativeMethods.TokenQuery, out tokenHandle))
                return false;

            // Determine buffer size
            NativeMethods.GetTokenInformation(tokenHandle, NativeMethods.TokenGroups, IntPtr.Zero, 0, out int length);
            tokenInfo = Marshal.AllocHGlobal(length);

            if (!NativeMethods.GetTokenInformation(tokenHandle, NativeMethods.TokenGroups, tokenInfo, length, out _))
                return false;

            // Create the well-known SID for the Administrators group
            var ntAuthority = new NativeMethods.SidIdentifierAuthority { Value = new byte[] { 0, 0, 0, 0, 0, 5 } };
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
            int groupCount = Marshal.ReadInt32(tokenInfo);
            IntPtr iter = IntPtr.Add(tokenInfo, 4); // skip GroupCount field
            int sidAndAttrSize = IntPtr.Size * 2;

            for (int i = 0; i < groupCount; i++)
            {
                IntPtr sidPtr = Marshal.ReadIntPtr(iter);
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
}

#endif