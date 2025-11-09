using CoreLibrary.Logging;
using DapperLibrary.Installation.Tests.Internals;
using DapperLibrary.MockSqlServer.Interfaces;
using DapperLibrary.MockSqlServer.SqlServer;
using NSubstitute;
using Xunit;
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.Installation.Tests;

public class LocalDbEnsurerInternalTests
{
    private readonly ILocalDb _localDbMock;
    private readonly IInstallationEnsurer _installationEnsurerMock;
    private readonly IFileDownloader _fileDownloaderMock;
    private readonly LocalDbEnsurerInternal<TestDapperContext> _localDbEnsurer;

    public LocalDbEnsurerInternalTests()
    {
        _localDbMock = Substitute.For<ILocalDb>();
        _installationEnsurerMock = Substitute.For<IInstallationEnsurer>();
        _fileDownloaderMock = Substitute.For<IFileDownloader>();

        _localDbEnsurer = new LocalDbEnsurerInternal<TestDapperContext>(Substitute.For<ILogger>())
        {
            GetLocalDb = () => _localDbMock,
            installationEnsurer = _installationEnsurerMock,
            FileDownloader = _fileDownloaderMock
        };
    }

    [Fact]
    public void EnsureLocalDb_ShouldUseProvidedDatabasePath()
    {
        // Arrange
        var databasePath = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, $"TestDb{Guid.NewGuid()}.mdf");
        _installationEnsurerMock.EnsureIsInstalled(Arg.Any<IFileDownloader>(),
            Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<string[]>()).Returns(true);
        _localDbEnsurer.Disposed += (s, e) =>
        {
            File.Delete(databasePath);
            File.Delete(Path.ChangeExtension(databasePath, ".ldf"));
        };

        // Act
        var result = _localDbEnsurer.EnsureLocalDb(databasePath, false);

        // Assert
        Assert.NotNull(result.Context);
        Assert.Equal(databasePath, result.DbPathName);
        _localDbMock.Received(1).CreateDatabase(databasePath, false);
    }

    [Fact]
    public void EnsureLocalDb_ShouldDownloadAndInstallLocalDbIfNotInstalled()
    {
        // Arrange
        var databasePath = "C:\\temp\\testdb.mdf";

        // Act
        _localDbEnsurer.EnsureLocalDb(databasePath, false);

        // Assert
        _installationEnsurerMock.Received(1).EnsureIsInstalled(
            _fileDownloaderMock,
            "https://download.microsoft.com/download/7/c/1/7c14e92e-bdcb-4f89-b7cf-93543e7112d1/SqlLocalDB.msi", Arg.Any<bool>(),
            Arg.Any<string[]>());
    }

    [Fact]
    public void EnsureLocalDb_ShouldDetachDatabaseOnContextDisposed()
    {
        // Arrange
        var dbName = $"TestDb{Guid.NewGuid()}";
        var databasePath = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, $"{dbName}.mdf");
        _localDbEnsurer.GetLocalDb = () => _localDbMock;
        _installationEnsurerMock.EnsureIsInstalled(Arg.Any<IFileDownloader>(),
            Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<string[]>()).Returns(true);
        _localDbEnsurer.Disposed += (s, e) =>
        {
            File.Delete(databasePath);
            File.Delete(Path.ChangeExtension(databasePath, ".ldf"));
        };
        var db = _localDbEnsurer.EnsureLocalDb(databasePath, false);

        // Act
        db.Context.Dispose();

        // Assert
        _localDbMock.Received(1).DetachDatabase(dbName, databasePath, false);
    }

    [Fact]
    public void EnsureLocalDb_WithEmptyDatabasePath_ShouldUseDefaultConnectionString()
    {
        // Arrange
        string? databasePath = null;
        _installationEnsurerMock.EnsureIsInstalled(Arg.Any<IFileDownloader>(),
            Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<string[]>()).Returns(true);


        // Act
        var result = _localDbEnsurer.EnsureLocalDb(databasePath, false);

        // Assert
        Assert.NotNull(result.Context);
        Assert.Null(result.DbPathName);
        _localDbMock.DidNotReceive().CreateDatabase(Arg.Any<string>(), Arg.Any<bool>());
    }
}