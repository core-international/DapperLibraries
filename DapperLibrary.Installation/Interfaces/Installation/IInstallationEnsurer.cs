
using System.Collections.Generic;

namespace DapperLibrary.Interfaces.Installation;

public interface IInstallationEnsurer
{
    void EnsureIsInstalled(string urlOrPath, params string[] keywords);

    List<string> GetInstalledApps();
}