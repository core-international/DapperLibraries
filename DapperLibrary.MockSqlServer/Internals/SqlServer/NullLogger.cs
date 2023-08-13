#if NET45
using System;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.MockSqlServer.SqlServer;

internal class NullLogger : ILogger, IDisposable
{
    public static NullLogger Instance { get; } = new NullLogger();

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
    {
                
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return true;
    }

    public IDisposable BeginScope<TState>(TState state)
    {
        return this;
    }

    public void Dispose()
    {
    }
}
#endif