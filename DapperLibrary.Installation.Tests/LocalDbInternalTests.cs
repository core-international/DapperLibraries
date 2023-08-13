using System.Diagnostics;
using DapperLibrary.DbContexts;
using DapperLibrary.Installation.Tests.Internals;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.MockSqlServer.Interfaces.SqlServer;
using DapperLibrary.MockSqlServer.SqlServer;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Installation.Tests;

public class LocalDbInternalTests
{
    private readonly ILogger _loggerMock;
    private readonly LocalDbInternal<TestDapperContext> _localDbInternal;
    private readonly ILocalDbEnsurer _localDbEnsurerMock;
    private readonly IDapperContext _dapperContextMock;

    public LocalDbInternalTests()
    {
        _loggerMock = Substitute.For<ILogger>();
        _localDbInternal = Substitute.ForPartsOf<LocalDbInternal<TestDapperContext>>(_loggerMock);
        _localDbEnsurerMock = Substitute.For<ILocalDbEnsurer>();
        _dapperContextMock = MockedSqlDapperContext.GetInstance();

        // Inject the dependencies using NSubstitute
        _localDbInternal.GetInstanceNonStatic(_loggerMock).Returns(_localDbInternal);
    }

    [Fact]
    public void CreateDatabase_ShouldCreateNewDatabase_WhenDbFileNameIsNotProvided()
    {
        // Arrange
        var dbName = "TestDb";
        var dbFileName = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, "TestDb.mdf");
        if (File.Exists(dbFileName))
        {
            File.Delete(dbFileName);
        }
        _localDbEnsurerMock.EnsureLocalDb().Returns((_dapperContextMock, dbFileName));

        // Act
        var result = _localDbInternal.CreateDatabase(dbName, dbFileName);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void CreateDatabase_ShouldDetachAndDeleteExistingDatabaseFiles_WhenAttachExistingDbIsFalse()
    {
        // Arrange
        _localDbInternal.AttachExistingDb = false;
        var dbName = "TestDb";
        var dbFileName = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, "TestDb.mdf");
        if (File.Exists(dbFileName))
        {
            File.Delete(dbFileName);
        }
        _localDbEnsurerMock.EnsureLocalDb().Returns((_dapperContextMock, dbFileName));

        // Act
        var result = _localDbInternal.CreateDatabase(dbName, dbFileName);
        _dapperContextMock.DbPathName = dbFileName;
        _dapperContextMock.Dispose();

        // Assert
        Assert.True(result);
        Assert.False(File.Exists(dbFileName)); // Check if file is deleted
    }

    [Fact]
    public void DetachDatabase_ShouldDetachDatabase_WhenDbFileNameIsProvided()
    {
        // Arrange
        var dbName = "TestDb";
        var dbFileName = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, "TestDb.mdf");
        if (File.Exists(dbFileName))
        {
            File.Delete(dbFileName);
        }
        _localDbEnsurerMock.EnsureLocalDb().Returns((_dapperContextMock, dbFileName));

        // Act
        var result = _localDbInternal.DetachDatabase(dbName, dbFileName);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void GetLocalDb_ShouldCreateAndOpenConnection_WhenDatabaseFileDoesNotExists()
    {
        // Arrange
        var dbName = "TestDb";
        var dbFolder = "C:\\Temp";
        var dbFileName = Path.Combine(dbFolder, dbName + ".mdf");

        if (!Directory.Exists(dbFolder))
        {
            Directory.CreateDirectory(dbFolder);
        }

        if (File.Exists(dbFileName))
        {
            File.Delete(dbFileName);
        }

        // Act
        var connection = _localDbInternal.GetLocalDb(dbName, dbFolder);
        var connectionState = connection!.State;
        connection.Dispose();

        // Assert
        Assert.NotNull(connection);
        Assert.Equal(System.Data.ConnectionState.Open, connectionState);
    }

    [Fact]
    public void GetLocalDb_ShouldDeleteAndRecreateDatabase_WhenDeleteIfExistsIsTrue()
    {
        // Arrange
        var dbName = "TestDb";
        var dbFolder = "C:\\Temp";
        var dbFileName = Path.Combine(dbFolder, dbName + ".mdf");
        File.Create(dbFileName).Dispose();

        // Act
        var connection = _localDbInternal.GetLocalDb(dbName, dbFolder, deleteIfExists: true);

        // Assert
        Assert.NotNull(connection);
        Assert.Equal(System.Data.ConnectionState.Open, connection.State);
        _localDbInternal.Received().CreateDatabase(dbName, dbFileName);
    }

    [Fact]
    public void GetInstance_ShouldReturnSameInstance_WhenCalledMultipleTimes()
    {
        // Act
        var instance1 = LocalDbInternal<TestDapperContext>.GetInstance(_loggerMock);
        var instance2 = LocalDbInternal<TestDapperContext>.GetInstance(_loggerMock);

        // Assert
        Assert.Same(instance1, instance2);
    }
}