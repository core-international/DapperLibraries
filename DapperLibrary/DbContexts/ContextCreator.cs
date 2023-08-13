#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using Configuration_ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using Configuration_ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif
using System;

namespace DapperLibrary.DbContexts;

public class ContextCreator : IDisposable
{
    private readonly ContextCreator? _contextCreator;

    internal ContextCreator()
    {
        
    }

    public ContextCreator(ContextCreator? contextCreator)
    {
        _contextCreator = contextCreator;
        if (contextCreator != null)
        {
            contextCreator.ContextCreated += (_, e) =>
                ContextCreated?.Invoke(this, e);
        }
    }

    public Func<Configuration_ConnectionStringSettings?, IDapperContext?>? CreateContext { get; set; }

    public void Dispose()
    {
        if (_contextCreator != null)
        {
            DapperContext.ContextCreator = _contextCreator;
            CreateContext = null;
        }
    }

    public event EventHandler<ValueEventArgs<IDapperContext>>? ContextCreated;

    public event EventHandler<CancelValueEventArgs<Configuration_ConnectionStringSettings>>? CreatingConnection;

    public ValueEventArgs<IDapperContext> RaiseContextCreated(
        IDapperContext? dapperContext)
    {
        var valueEventArgs = new ValueEventArgs<IDapperContext>(dapperContext);
        ContextCreated?.Invoke(this, valueEventArgs);
        return valueEventArgs;
    }

    internal CancelValueEventArgs<Configuration_ConnectionStringSettings> RaiseCreatingConnection(
        Configuration_ConnectionStringSettings? connection)
    {
        var cancelValueEventArgs = new CancelValueEventArgs<Configuration_ConnectionStringSettings>(connection);
        CreatingConnection?.Invoke(this, cancelValueEventArgs);
        return cancelValueEventArgs;
    }
}