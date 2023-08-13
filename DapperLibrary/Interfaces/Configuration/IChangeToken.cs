#if NET35 || NET40
using System;

namespace DapperLibrary.Configuration
{
    public interface IChangeToken
    {
        bool HasChanged { get; }

        bool ActiveChangeCallbacks { get; }

        IDisposable RegisterChangeCallback(Action<object> callback, object state);
    }
}
#endif