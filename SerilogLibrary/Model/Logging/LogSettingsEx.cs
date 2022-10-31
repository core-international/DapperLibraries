using Serilog;
using Serilog.Events;

namespace SerilogLibrary.Model.Logging;

/// <summary>
///     LogSettings class.
/// </summary>
public class LogSettingsEx
{
    /// <summary>
    ///     The path-
    /// </summary>
    private string _path = null!;

    /// <summary>
    ///     Gets or sets the log level.
    /// </summary>
    /// <value>The log level.</value>
    public LogEventLevel LogLevel { get; set; }

    /// <summary>
    ///     Gets or sets the rolling interval.
    /// </summary>
    /// <value>The rolling interval.</value>
    public RollingInterval RollingInterval { get; set; }

    /// <summary>
    ///     Gets or sets the retained file count limit.
    /// </summary>
    /// <value>The retained file count limit.</value>
    public int RetainedFileCountLimit { get; set; }

    /// <summary>
    ///     Gets or sets the path.
    /// </summary>
    /// <value>The path.</value>
    public string Path
    {
        get => _path;
        set
        {
            var path = System.Environment.ExpandEnvironmentVariables(value);
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
            _path = path;
        }
    }

    /// <summary>
    ///     Gets or sets the flush interval.
    /// </summary>
    /// <value>The flush interval.</value>
    public TimeSpanEx? FlushInterval { get; set; }

    public class TimeSpanEx
    {
        public int Hour { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }
    }

    public LogSettings ToLogSetting()
    {
        return new LogSettings()
        {
            FlushInterval = new System.TimeSpan(this.FlushInterval!.Hour, FlushInterval.Minutes, FlushInterval.Seconds),
            LogLevel = this.LogLevel,
            Path = this.Path,
            RetainedFileCountLimit = this.RetainedFileCountLimit,
            RollingInterval = this.RollingInterval
        };
    }
}