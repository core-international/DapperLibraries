namespace DapperLibrary;

public interface IFileDownloader
{
    void DownloadFile(string urlOrPath, string fileName);
}