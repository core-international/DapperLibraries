using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Logging;

public class DapperLogger(ILogger? microsoftLogger) : System.Diagnostics.ILogger
{

    private static readonly Func<FormattedLogValues, Exception?, string> _messageFormatter = MessageFormatter;

    public void Log(DiagnosticLevel level, Exception? exception, string? message, string? title)
    {
        DoLog(level, exception, message, title);
    }

    public Task LogAsync(DiagnosticLevel level, Exception? exception, string? message, string? title)
    {
        DoLog(level, exception, message, title);
        return TaskEx.CompletedTask;
    }

    public event CancelEventHandler<LoggingInfo>? BeforeLogging;
    public event EventHandler<ValueEventArgs<LoggingInfo>>? Logged;

    private void DoLog(DiagnosticLevel level, Exception? exception, string? message, string? title)
    {
        var cancelValueEventArgs =
            new CancelValueEventArgs<LoggingInfo>(new LoggingInfo(level, exception, message, title));
        BeforeLogging?.Invoke(this, cancelValueEventArgs);
        if (cancelValueEventArgs.Cancel)
        {
            return;
        }

        microsoftLogger?.Log(ToLogLevel(level), 0, new FormattedLogValues(message), exception, 
            _messageFormatter);
        Logged?.Invoke(this, new ValueEventArgs<LoggingInfo>(cancelValueEventArgs.Value));
    }

    private static string MessageFormatter(FormattedLogValues state, Exception? error)
    {
        return state.ToString();
    }

    private static LogLevel ToLogLevel(DiagnosticLevel diagnosticLevel)
    {
        return diagnosticLevel switch
        {
            DiagnosticLevel.None => LogLevel.None,
            DiagnosticLevel.Default => LogLevel.Information,
            DiagnosticLevel.Trace => LogLevel.Trace,
            DiagnosticLevel.Debug => LogLevel.Debug,
            DiagnosticLevel.Information => LogLevel.Information,
            DiagnosticLevel.Warning => LogLevel.Warning,
            DiagnosticLevel.Error => LogLevel.Error,
            DiagnosticLevel.Fatal => LogLevel.Critical,

            _ => LogLevel.None
        };
    }
}