using DapperLibrary.Extensions.Archive.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Extensions.Archive.Tests;

/// <summary>
/// <see cref="ArchiveSetting"/> is the configuration the whole workflow reads: the two prefixes that
/// decide which tables are archived and what the archive is called, the master switch, and the hook
/// that resolves a table's primary keys.
/// </summary>
public class ArchiveSettingTests
{
    [Fact]
    public void Constructor_KeepsEveryValueItWasGiven()
    {
        // Arrange
        var keys = new PrimaryKeysForNamedColumns("Id");

        // Act
        var setting = new ArchiveSetting("Tmp_", "Arch_", true, keys);

        // Assert
        Assert.Equal("Tmp_", setting.PrefixToArchive);
        Assert.Equal("Arch_", setting.PrefixArchived);
        Assert.True(setting.IsArchiveEnabled);
        Assert.Same(keys, setting.PrimaryKeysForTableType);
    }

    [Fact]
    public void TheSwitchAndPrefixes_CanBeChangedAfterConstruction()
    {
        // Arrange - callers bind these to configuration that can be reloaded, so they are settable;
        // the key resolver is fixed for the lifetime of the setting.
        var setting = new ArchiveSetting("Tmp_", "Arch_", true, new PrimaryKeysForNamedColumns("Id"));

        // Act
        setting.PrefixToArchive = "Staging_";
        setting.PrefixArchived = "History_";
        setting.IsArchiveEnabled = false;

        // Assert
        Assert.Equal("Staging_", setting.PrefixToArchive);
        Assert.Equal("History_", setting.PrefixArchived);
        Assert.False(setting.IsArchiveEnabled);
    }
}
