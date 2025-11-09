using System;
using System.IO;
using Serilog;
using Serilog.Events;

namespace SerilogLibrary.Logging;

public class LogSettings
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

    public TimeSpan FlushInterval { get; set; }
}