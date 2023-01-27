// ***********************************************************************
// Assembly         : DataAccessLibrary.Installation
// Author           : Piero Viano
// Created          : 03-02-2022
//
// Last Modified By : Piero Viano
// Last Modified On : 03-02-2022
// ***********************************************************************
// <copyright file="InstallationEnsurerInternal.cs" company="Piero Viano">
//     Copyright (c) Piero Viano. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using DapperLibrary.Interfaces.Installation;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace DapperLibrary.Internals.Installation
{
    /// <summary>
    ///     Class InstallationEnsurerInternal.
    ///     Implements the <see cref="IInstallationEnsurer" />
    /// </summary>
    /// <seealso cref="IInstallationEnsurer" />
    internal class InstallationEnsurerInternal : IInstallationEnsurer
    {
        private readonly ILogger? _logger;

        public InstallationEnsurerInternal(ILogger? logger = null)
        {
            _logger = logger;
        }

        /// <summary>
        ///     Ensures the is installed.
        /// </summary>
        /// <param name="urlOrPath">The URL or path.</param>
        /// <param name="keywords">The keywords.</param>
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
                    _logger?.LogError(0, e, $"Error in {nameof(EnsureIsInstalled)}");
                }
            }
        }

        /// <summary>
        ///     Gets the installed apps.
        /// </summary>
        /// <returns>List&lt;System.String&gt;.</returns>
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

        /// <summary>
        ///     Gets the installed apps.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <param name="uninstallKey">The uninstall key.</param>
        /// <param name="is64">if set to <c>true</c> [is64].</param>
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

        /// <summary>
        ///     Determines whether [is local path] [the specified p].
        /// </summary>
        /// <param name="p">The p.</param>
        /// <returns><c>true</c> if [is local path] [the specified p]; otherwise, <c>false</c>.</returns>
        private static bool IsLocalPath(string p)
        {
            return new Uri(p).IsFile;
        }
    }
}