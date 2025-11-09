using System;
using Microsoft.Extensions.Logging;

namespace SerilogLibrary.Logging;

public class LoggerFilterRule
{
    public LoggerFilterRule(string? providerName, string? categoryName, LogLevel? logLevel, 
        Func<string, string, LogLevel, bool>? filter)
    {
        ProviderName = providerName;
        CategoryName = categoryName;
        LogLevel = logLevel;
        Filter = filter;
    }

    public string? ProviderName { get; }

    public string? CategoryName { get; }

    public LogLevel? LogLevel { get; }

    public Func<string, string, LogLevel, bool>? Filter { get; }

    public override string ToString()
    {
        return $"{nameof(ProviderName)}: '{ProviderName}', {nameof(CategoryName)}: '{CategoryName}', {
            nameof(LogLevel)}: '{LogLevel}', {nameof(Filter)}: '{Filter}'";
    }
}