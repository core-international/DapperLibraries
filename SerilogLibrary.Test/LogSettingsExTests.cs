using Serilog;
using Serilog.Events;
using SerilogLibrary.Logging;

namespace SerilogLibrary.Test;

public class LogSettingsExTests
{
    [Fact]
    public void Path_Should_Expand_Environment_Variables()
    {
        // Arrange
        var logSettingsEx = new LogSettingsEx();
        string originalPath = "%TEMP%\\logs";
        string expectedExpandedPath = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, "logs");

        // Act
        logSettingsEx.Path = originalPath;

        // Assert
        Assert.Equal(expectedExpandedPath, logSettingsEx.Path);
    }

    [Fact]
    public void ToLogSetting_Should_Convert_LogSettingsEx_To_LogSettings_With_FlushInterval()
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
        Assert.NotNull(logSettings);
        Assert.Equal(LogEventLevel.Information, logSettings.LogLevel);
        Assert.Equal("logs", logSettings.Path);
        Assert.Equal(5, logSettings.RetainedFileCountLimit);
        Assert.Equal(RollingInterval.Day, logSettings.RollingInterval);
        Assert.Equal(TimeSpan.FromHours(1).Add(TimeSpan.FromMinutes(30)), logSettings.FlushInterval);
    }

    [Fact]
    public void ToLogSetting_Should_Convert_LogSettingsEx_To_LogSettings_With_Null_FlushInterval()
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
        Assert.NotNull(logSettings);
        Assert.Equal(LogEventLevel.Debug, logSettings.LogLevel);
        Assert.Equal("logs", logSettings.Path);
        Assert.Equal(3, logSettings.RetainedFileCountLimit);
        Assert.Equal(RollingInterval.Hour, logSettings.RollingInterval);
        Assert.Equal(TimeSpan.Zero, logSettings.FlushInterval);
    }

    [Fact]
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
        Assert.NotNull(logSettings);
        Assert.Equal(LogEventLevel.Warning, logSettings.LogLevel);
        Assert.Equal("logs", logSettings.Path);
        Assert.Equal(10, logSettings.RetainedFileCountLimit);
        Assert.Equal(RollingInterval.Month, logSettings.RollingInterval);
    }

    [Fact]
    public void ToLogSetting_Should_Convert_LogSettingsEx_With_Zero_TimeSpanEx()
    {
        // Arrange
        var logSettingsEx = new LogSettingsEx
        {
            LogLevel = LogEventLevel.Error,
            Path = "logs",
            RetainedFileCountLimit = 5,
            RollingInterval = RollingInterval.Hour,
            FlushInterval = new LogSettingsEx.TimeSpanEx
            {
                Hour = 0,
                Minutes = 0,
                Seconds = 0
            }
        };

        // Act
        var logSettings = logSettingsEx.ToLogSetting();

        // Assert
        Assert.NotNull(logSettings);
        Assert.Equal(LogEventLevel.Error, logSettings.LogLevel);
        Assert.Equal("logs", logSettings.Path);
        Assert.Equal(5, logSettings.RetainedFileCountLimit);
        Assert.Equal(RollingInterval.Hour, logSettings.RollingInterval);
        Assert.Equal(TimeSpan.Zero, logSettings.FlushInterval);
    }
}