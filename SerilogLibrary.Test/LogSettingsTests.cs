using Serilog;
using Serilog.Events;
using SerilogLibrary.Logging;

namespace SerilogLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class LogSettingsTests
{
#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Path_Should_Expand_Environment_Variables()
    {
        // Arrange
        var logSettings = new LogSettings();
        string originalPath = "%TEMP%\\log.txt";
        string expectedExpandedPath = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, "log.txt");

        // Act
        logSettings.Path = originalPath;

        // Assert
#if NET35 || NET40
        Assert.IsTrue(expectedExpandedPath == logSettings.Path);
#else
        Assert.Equal(expectedExpandedPath, logSettings.Path);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ToLogSetting_Should_Convert_LogSettingsEx_To_LogSettings()
    {
        // Arrange
        var logSettingsEx = new LogSettingsEx
        {
            LogLevel = LogEventLevel.Information,
            Path = "logs",
            RetainedFileCountLimit = 5,
            RollingInterval = RollingInterval.Day,
            FlushInterval = new LogSettingsEx.TimeSpanEx
            {
                Hour = 1,
                Minutes = 30,
                Seconds = 0
            }
        };

        // Act
        var logSettings = logSettingsEx.ToLogSetting();

        // Assert
#if NET35 || NET40
        Assert.IsTrue(logSettings != null);
        Assert.IsTrue(LogEventLevel.Information == logSettings!.LogLevel);
        Assert.IsTrue("logs" == logSettings.Path);
        Assert.IsTrue(5 == logSettings.RetainedFileCountLimit);
        Assert.IsTrue(RollingInterval.Day == logSettings.RollingInterval);
        Assert.IsTrue(TimeSpan.FromHours(1).Add(TimeSpan.FromMinutes(30)) == logSettings.FlushInterval);
#else
        Assert.NotNull(logSettings);
        Assert.Equal(LogEventLevel.Information, logSettings.LogLevel);
        Assert.Equal("logs", logSettings.Path);
        Assert.Equal(5, logSettings.RetainedFileCountLimit);
        Assert.Equal(RollingInterval.Day, logSettings.RollingInterval);
        Assert.Equal(TimeSpan.FromHours(1).Add(TimeSpan.FromMinutes(30)), logSettings.FlushInterval);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ToLogSetting_Should_Convert_LogSettingsEx_With_Null_FlushInterval()
    {
        // Arrange
        var logSettingsEx = new LogSettingsEx
        {
            LogLevel = LogEventLevel.Debug,
            Path = "logs",
            RetainedFileCountLimit = 3,
            RollingInterval = RollingInterval.Hour,
            FlushInterval = null
        };

        // Act
        var logSettings = logSettingsEx.ToLogSetting();

        // Assert
#if NET35 || NET40
        Assert.IsTrue(logSettings != null);
        Assert.IsTrue(LogEventLevel.Debug == logSettings!.LogLevel);
        Assert.IsTrue("logs" == logSettings.Path);
        Assert.IsTrue(3 == logSettings.RetainedFileCountLimit);
        Assert.IsTrue(RollingInterval.Hour == logSettings.RollingInterval);
        Assert.IsTrue(TimeSpan.Zero == logSettings.FlushInterval);
#else
        Assert.NotNull(logSettings);
        Assert.Equal(LogEventLevel.Debug, logSettings.LogLevel);
        Assert.Equal("logs", logSettings.Path);
        Assert.Equal(3, logSettings.RetainedFileCountLimit);
        Assert.Equal(RollingInterval.Hour, logSettings.RollingInterval);
        Assert.Equal(TimeSpan.Zero, logSettings.FlushInterval);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ToLogSetting_Should_Convert_LogSettingsEx_With_Negative_TimeSpanEx()
    {
        // Arrange
        var logSettingsEx = new LogSettingsEx
        {
            LogLevel = LogEventLevel.Warning,
            Path = "logs",
            RetainedFileCountLimit = 10,
            RollingInterval = RollingInterval.Month,
            FlushInterval = new LogSettingsEx.TimeSpanEx
            {
                Hour = -1,
                Minutes = 30,
                Seconds = 0
            }
        };

        // Act
        var logSettings = logSettingsEx.ToLogSetting();

        // Assert
#if NET35 || NET40
        Assert.IsTrue(logSettings != null);
        Assert.IsTrue(LogEventLevel.Warning == logSettings!.LogLevel);
        Assert.IsTrue("logs" == logSettings.Path);
        Assert.IsTrue(10 == logSettings.RetainedFileCountLimit);
        Assert.IsTrue(RollingInterval.Month == logSettings.RollingInterval);
#else
        Assert.NotNull(logSettings);
        Assert.Equal(LogEventLevel.Warning, logSettings.LogLevel);
        Assert.Equal("logs", logSettings.Path);
        Assert.Equal(10, logSettings.RetainedFileCountLimit);
        Assert.Equal(RollingInterval.Month, logSettings.RollingInterval);
#endif
    }
}