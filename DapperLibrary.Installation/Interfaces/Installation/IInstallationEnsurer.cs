namespace DapperLibrary.Installation;

public interface IInstallationEnsurer
{
    void EnsureIsInstalled(IFileDownloader fileDownloader, string urlOrPath, params string[] keywords);
}