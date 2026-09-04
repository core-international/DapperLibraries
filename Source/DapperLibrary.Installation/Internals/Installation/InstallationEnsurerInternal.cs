using Microsoft.Win32;
using System.Diagnostics;
#if NET6_0_OR_GREATER
using DapperLibrary.Docker;
using System.Runtime.InteropServices;
#endif

namespace DapperLibrary.Installation;

internal class InstallationEnsurerInternal : IInstallationEnsurer
{
    private readonly ILogger? _logger;
    public IFile File { get; set; } = InputOutput.Instance.File;

    public InstallationEnsurerInternal(ILogger? logger)
    {
        _logger = logger;
    }

    public virtual bool EnsureIsInstalled(IFileDownloader fileDownloader, string urlOrPath, bool useDocker, 
        params string[] keywords)
    {
#if NET6_0_OR_GREATER
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) &&
                useDocker)
            {
                DockerInstaller.Instance.EnsureIsInstalled();
                return false;
            }
        }
        catch (Exception e)
        {
            LoggerFactoryContainer.Instance.LoggerFactory.Error(e);
        }
#endif
        var installedApps = GetInstalledApps().Select(ia => ia ?? string.Empty).ToList();
        var ensureLocalDb = installedApps.Any(ia => keywords.All(ia.Contains));

        if (!ensureLocalDb)
        {
            var changeExtension =
                InputOutput.Instance.Path.ChangeExtension(
                    InputOutput.Instance.Path.Combine(System.Environment.GetEnvironmentVariable("TEMP") ?? 
                                                      System.Environment.CurrentDirectory,
                                                      Guid.NewGuid().ToString()),
                    ".msi");
            if (!IsLocalPath(urlOrPath))
            {
                fileDownloader.DownloadFile(urlOrPath, changeExtension);
            }
            else
            {
                File.Copy(urlOrPath, changeExtension);
            }

            var installerProcess = new System.Diagnostics.Process();
            var processInfo = new ProcessStartInfo
            {
                Arguments = $@"/i  string.Empty{changeExtension}string.Empty  /q",
                FileName = InputOutput.Instance.Path.Combine(
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.System),
                    "msiexec.exe")
            };
            installerProcess.StartInfo = processInfo;
            installerProcess.Start();
            installerProcess.WaitForExit();
            try
            {
                File.Delete(changeExtension);
            }
            catch (Exception e)
            {
                _logger?.Log(DiagnosticLevel.Error, e, $"Error in {nameof(EnsureIsInstalled)}", 
                    null);
            }
        }

        return true;
    }

    public virtual List<string?> GetInstalledApps()
    {
        var list = new List<string?>();

        GetInstalledApps(list, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", false);

        if (System.Environment.Is64BitOperatingSystem)
        {
            GetInstalledApps(list, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", 
                true);
        }

        return list;
    }

    private void GetInstalledApps(List<string?> list, string uninstallKey, bool is64)
    {
        var localKey = is64
                ? RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
                : RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
        using var registryKey = localKey.OpenSubKey(uninstallKey);
        if (registryKey != null)
        {
            foreach (var skName in registryKey.GetSubKeyNames())
            {
                using var sk = registryKey.OpenSubKey(skName);
                list.Add(sk!.GetValue("DisplayName")?.ToString());
            }
        }
    }

    private static bool IsLocalPath(string p)
    {
        return new Uri(p).IsFile;
    }
}