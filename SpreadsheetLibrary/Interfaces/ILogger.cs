#if NET40 || NET35
using System;
#endif

#if NETFRAMEWORK
// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.Logging;

public interface ILogger
{
    void LogError(Exception e, string s);
    void LogError(string s);
    void LogInformation(string s);
}
#endif