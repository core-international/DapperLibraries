namespace DapperLibrary.Installation;

public interface IInstallationEnsurer
{
    bool EnsureIsInstalled(IFileDownloader fileDownloader, string urlOrPath, params string[] keywords);
}