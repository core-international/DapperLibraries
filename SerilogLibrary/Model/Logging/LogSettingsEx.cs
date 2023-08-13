using Serilog;
using Serilog.Events;

namespace SerilogLibrary.Logging;

public class LogSettingsEx
{
    private string _path = null!;

    public LogEventLevel LogLevel { get; set; }

    public RollingInterval RollingInterval { get; set; }

    public int RetainedFileCountLimit { get; set; }

    public string Path
    {
        get => _path;
        set
        {
            var path = System.Environment.ExpandEnvironmentVariables(value);
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path))!);
            _path = path;
        }
    }

    public TimeSpanEx? FlushInterval { get; set; }

    public class TimeSpanEx
    {
        public int Hour { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }
    }

    public LogSettings ToLogSetting()
    {
        var timeSpanEx = this.FlushInterval;
        if (timeSpanEx != null)
        {
            return new LogSettings()
            {
                FlushInterval =
                    new System.TimeSpan(timeSpanEx.Hour, FlushInterval.Minutes, FlushInterval.Seconds),
                LogLevel = this.LogLevel,
                Path = this.Path,
                RetainedFileCountLimit = this.RetainedFileCountLimit,
                RollingInterval = this.RollingInterval
            };
        }

        return new LogSettings()
        {
            LogLevel = this.LogLevel,
            Path = this.Path,
            RetainedFileCountLimit = this.RetainedFileCountLimit,
            RollingInterval = this.RollingInterval
        };

    }
}