using System;
using System.IO;
using Serilog;
using Serilog.Events;

namespace SerilogLibrary.Logging;

public class LogSettingsEx
{
    public LogEventLevel LogLevel { get; set; }

    public RollingInterval RollingInterval { get; set; }

    public int RetainedFileCountLimit { get; set; }

    public string Path
    {
        get;
        set
        {
            var path = Environment.ExpandEnvironmentVariables(value);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path))!);
            field = path;
        }
    } = null!;

    public TimeSpanEx? FlushInterval { get; set; }

    public class TimeSpanEx
    {
        public int Hour { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }
    }

    public LogSettings ToLogSetting()
    {
        var timeSpanEx = FlushInterval;
        if (timeSpanEx != null)
        {
            return new LogSettings
            {
                FlushInterval =
                    new TimeSpan(timeSpanEx.Hour, FlushInterval?.Minutes??0, FlushInterval?.Seconds??0),
                LogLevel = LogLevel,
                Path = Path,
                RetainedFileCountLimit = RetainedFileCountLimit,
                RollingInterval = RollingInterval
            };
        }

        return new LogSettings
        {
            LogLevel = LogLevel,
            Path = Path,
            RetainedFileCountLimit = RetainedFileCountLimit,
            RollingInterval = RollingInterval
        };

    }
}