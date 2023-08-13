using NSubstitute;
using System.Diagnostics;
using Xunit;
using ILogger = System.Diagnostics.ILogger;

namespace DapperLibrary.Installation.Tests;

public class InstallationEnsurerInternalTests
{
    [Fact]
    public void EnsureIsInstalled_DoesNotDownloadOrInstall_WhenKeywordsAreFound()
    {
        // Arrange
        var logger = Substitute.For<ILogger>();
        var fileDownloader = Substitute.For<IFileDownloader>();
        var installationEnsurer = Substitute.ForPartsOf<InstallationEnsurerInternal>(logger);

        var keywords = new[] { "App" };
        var installedApps = new List<string?> { "MyApp" };
        installationEnsurer.When(x => x.GetInstalledApps()).DoNotCallBase();
        installationEnsurer.GetInstalledApps().Returns(installedApps);

        // Act
        installationEnsurer.EnsureIsInstalled(fileDownloader, "https://example.com/installer.msi", keywords);

        // Assert
        fileDownloader.DidNotReceive().DownloadFile(Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public void EnsureIsInstalled_DownloadsAndInstalls_WhenKeywordsAreNotFound()
    {
        // Arrange
        var logger = Substitute.For<ILogger>();
        var fileDownloader = Substitute.For<IFileDownloader>();
        var installationEnsurer = Substitute.ForPartsOf<InstallationEnsurerInternal>(logger);

        var keywords = new[] { "App" };
        var installedApps = new List<string?>(); // No apps installed
        installationEnsurer.When(x => x.GetInstalledApps()).DoNotCallBase();
        installationEnsurer.GetInstalledApps().Returns(installedApps);

        // Simulate environment
        var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".msi");

        // Act
        installationEnsurer.EnsureIsInstalled(fileDownloader, "https://example.com/installer.msi", keywords);

        // Assert
        fileDownloader.Received(1).DownloadFile("https://example.com/installer.msi", Arg.Any<string>());
    }

    [Fact]
    public void EnsureIsInstalled_LogsError_WhenFileDeletionFails()
    {
        // Arrange
        var logger = Substitute.For<ILogger>();
        var fileDownloader = Substitute.For<IFileDownloader>();
        var installationEnsurer = Substitute.ForPartsOf<InstallationEnsurerInternal>(logger);

        var keywords = new[] { "App" };
        var installedApps = new List<string?>(); // No apps installed
        installationEnsurer.When(x => x.GetInstalledApps()).DoNotCallBase();
        installationEnsurer.GetInstalledApps().Returns(installedApps);
        installationEnsurer.File = Substitute.For<IFile>();
        installationEnsurer.File.When(x => x.Delete(Arg.Any<string>()))
            .Do(call => throw new Exception("Deletion failed"));

        // Act
        installationEnsurer.EnsureIsInstalled(fileDownloader, "https://example.com/installer.msi", keywords);

        // Assert
        logger.Received(1).Log(Arg.Any<DiagnosticLevel>(), Arg.Any<Exception>(), Arg.Is<string>(msg => msg.Contains("Error in EnsureIsInstalled")), Arg.Any<string>());
    }
}