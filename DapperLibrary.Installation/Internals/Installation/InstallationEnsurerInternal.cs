
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using DapperLibrary.Interfaces.Installation;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace DapperLibrary.Internals.Installation;

internal class InstallationEnsurerInternal : IInstallationEnsurer
{
    private readonly ILogger? _logger;

    public InstallationEnsurerInternal(ILogger? logger = null)
    {
        _logger = logger;
    }

    public void EnsureIsInstalled(string urlOrPath, params string[] keywords)
    {
        var installedApps = GetInstalledApps().Select(ia => ia ?? string.Empty).ToList();
        var ensureLocalDb = installedApps.Any(ia => { return keywords.All(ia.Contains); });

        if (!ensureLocalDb)
        {
#pragma warning disable SYSLIB0014
            var webClient = new WebClient();
#pragma warning restore SYSLIB0014
            var changeExtension =
                Path.ChangeExtension(
                    Path.Combine(Environment.GetEnvironmentVariable("TEMP") ?? Environment.CurrentDirectory,
                        Guid.NewGuid().ToString()),
                    ".msi");
            if (!IsLocalPath(urlOrPath))
            {
                webClient.DownloadFile(
                    urlOrPath,
                    changeExtension);
            }
            else
            {
                File.Copy(urlOrPath, changeExtension);
            }

            var installerProcess = new Process();
            var processInfo = new ProcessStartInfo();
            processInfo.Arguments = $@"/i  ""{changeExtension}""  /q";
            processInfo.FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                "msiexec.exe");
            installerProcess.StartInfo = processInfo;
            installerProcess.Start();
            installerProcess.WaitForExit();
            try
            {
                File.Delete(changeExtension);
            }
            catch (Exception e)
            {
                _logger?.LogError(e, $"Error in {nameof(EnsureIsInstalled)}");
            }
        }
    }

    public List<string> GetInstalledApps()
    {
        var list = new List<string>();

        GetInstalledApps(list, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", false);

        if (
            Environment.Is64BitOperatingSystem
        )
        {
            GetInstalledApps(list, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", true);
        }

        return list;
    }

    private void GetInstalledApps(List<string> list, string uninstallKey, bool is64)
    {
        var localKey =
            is64
                ? RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,
                    RegistryView.Registry64)
                : RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,
                    RegistryView.Registry32);
        using (var registryKey = localKey.OpenSubKey(uninstallKey))
        {
            if (registryKey != null)
            {
                foreach (var skName in registryKey.GetSubKeyNames())
                {
                    using (var sk = registryKey.OpenSubKey(skName))
                    {
                        list.Add(sk.GetValue("DisplayName")?.ToString());
                    }
                }
            }
        }
    }

    private static bool IsLocalPath(string p)
    {
        return new Uri(p).IsFile;
    }
}