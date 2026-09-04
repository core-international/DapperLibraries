namespace DapperLibrary.Installation;

public interface IInstallationEnsurer
{
    bool EnsureIsInstalled(IFileDownloader fileDownloader, string urlOrPath, bool useDocker, params string[] keywords);
}