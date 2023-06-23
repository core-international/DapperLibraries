
using DapperLibrary.Interfaces.Installation;
using DapperLibrary.Internals.Installation;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Installation;

public class InstallationEnsurer
{
    private static IInstallationEnsurer? _instance;

    public static IInstallationEnsurer GetInstance(ILogger? logger = null)
    {
        return _instance ??= new InstallationEnsurerInternal(logger);
    }
}