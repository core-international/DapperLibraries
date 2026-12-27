using System.Runtime.InteropServices;
using Xunit;

namespace DapperLibrary.Docker.Tests;

/// <summary>
/// Runs the install scripts with stand-ins for the commands that would change the machine. They need <c>/bin/sh</c>:
/// on Windows there is nothing to run them with, and they pass without checking anything.
/// </summary>
public sealed class DockerInstallScriptsTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"docker-install-{Guid.NewGuid():N}");

    public DockerInstallScriptsTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, true);
    }

    [Theory]
    [InlineData(Architecture.X64, "https://desktop.docker.com/win/main/amd64/Docker%20Desktop%20Installer.exe")]
    [InlineData(Architecture.Arm64, "https://desktop.docker.com/win/main/arm64/Docker%20Desktop%20Installer.exe")]
    [InlineData(Architecture.X86, null)]
    public void Windows_DownloadsTheInstallerOfTheProcessor(Architecture architecture, string? expected)
    {
        Assert.Equal(expected, DockerInstaller.GetWindowsInstallerUrl(architecture));
    }

    [Theory]
    [InlineData("1", "arm64")]
    [InlineData("0", "amd64")]
    public void MacOs_InstallsTheImageOfTheProcessorAndDetachesIt(string isArm, string architecture)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return;
        }

        AddCommand("sysctl", $"echo {isArm}");

        Assert.True(Run(DockerInstallScripts.MacOs));

        Assert.Collection(Calls(),
            call => Assert.StartsWith($"curl -fsSL https://desktop.docker.com/mac/main/{architecture}/Docker.dmg", call),
            call => Assert.StartsWith("sudo hdiutil attach", call),
            call => Assert.Equal("sudo /Volumes/Docker/Docker.app/Contents/MacOS/install --user=someone", call),
            call => Assert.Equal("open -a Docker", call),
            call => Assert.Equal("sudo hdiutil detach /Volumes/Docker", call));
    }

    [Fact]
    public void MacOs_WhenTheInstallFails_DetachesTheImageAndFails()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return;
        }

        AddCommand("sysctl", "echo 1");
        AddCommand("sudo", "case \"$1\" in */install) exit 3;; esac");

        Assert.False(Run(DockerInstallScripts.MacOs));

        Assert.Equal("sudo hdiutil detach /Volumes/Docker", Calls().Last());
    }

    [Fact]
    public void Linux_RunsTheOfficialScriptWithSudo()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return;
        }

        // Writes to the error stream and reads its input, as installers do.
        AddCommand("sudo", "echo progress >&2; cat >/dev/null");

        Assert.True(Run(DockerInstallScripts.Linux));

        Assert.Collection(Calls(),
            call => Assert.StartsWith("curl -fsSL https://get.docker.com", call),
            call => Assert.Matches("^sudo sh .*get-docker\\.sh$", call));
    }

    [Fact]
    public void Linux_WhenTheDownloadFails_Fails()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return;
        }

        AddCommand("curl", "exit 22");

        Assert.False(Run(DockerInstallScripts.Linux));

        Assert.Single(Calls());
    }

    private bool Run(string script)
    {
        foreach (var command in new[] { "curl", "sudo", "hdiutil", "open" })
        {
            if (!File.Exists(Path.Combine(_folder, command)))
            {
                AddCommand(command, "exit 0");
            }
        }

        File.WriteAllText(Path.Combine(_folder, "id"), "#!/bin/sh\n[ \"$1\" = -u ] && echo 501 || echo someone\n");

        // With Windows line endings, as when compiled from a checkout that has them.
        return ShellScript.Run($"chmod +x '{_folder}'/*\nunset SUDO_USER\nPATH='{_folder}':$PATH\n{script}"
            .Replace("\r", string.Empty).Replace("\n", "\r\n"));
    }

    private void AddCommand(string name, string body)
    {
        File.WriteAllText(Path.Combine(_folder, name),
            $"#!/bin/sh\n[ {name} = sysctl ] || echo \"{name} $*\" >> '{_folder}/calls.log'\n{body}\n");
    }

    private string[] Calls()
    {
        return File.ReadAllLines(Path.Combine(_folder, "calls.log"));
    }
}
