using System.Net;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Installation.Tests;

public class FileDownloaderTests
{
    [Fact]
    public void DownloadFile_CallsWebClientDownloadFile_WithCorrectParameters()
    {
        // Arrange
        var mockWebClient = Substitute.For<InstallationWebClient>();
        var fileDownloader = new FileDownloader(mockWebClient);
        var url = "https://example.com/file.txt";
        var fileName = "file.txt";

        // Act
        fileDownloader.DownloadFile(url, fileName);

        // Assert
        mockWebClient.Received(1).DownloadFile(url, fileName);
    }
}