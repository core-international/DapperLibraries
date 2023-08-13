using System.Net;

namespace DapperLibrary;

public class FileDownloader : IFileDownloader
{
    private readonly InstallationWebClient _webClient;

    private FileDownloader(): this(null)
    {
    }

    internal FileDownloader(InstallationWebClient? webClient)
    {
        webClient ??= new InstallationWebClient();
        _webClient = webClient;
    }

    public static FileDownloader Instance { get; } = new FileDownloader();

    public void DownloadFile(string urlOrPath, string fileName)
    {
        _webClient.DownloadFile(urlOrPath, fileName);
    }
}