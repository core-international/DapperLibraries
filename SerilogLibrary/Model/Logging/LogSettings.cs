using Serilog;
using Serilog.Events;
using System;
using System.IO;

namespace SerilogLibrary.Model.Logging;

public class LogSettings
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
            var path = Environment.ExpandEnvironmentVariables(value);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
            _path = path;
        }
    }

    public TimeSpan FlushInterval { get; set; }
}