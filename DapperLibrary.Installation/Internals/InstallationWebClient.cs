namespace DapperLibrary;

internal class InstallationWebClient: System.Net.WebClient
{

    public new virtual void DownloadFile(string address, string fileName) =>
        base.DownloadFile(address, fileName);

}