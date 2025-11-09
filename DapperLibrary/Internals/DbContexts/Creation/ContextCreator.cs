using System;
using System.Diagnostics;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.Factory;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts.Creation;

internal class ContextCreator : IDisposable, IContextCreator
{
    private ILogger? getLogger;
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

    public ILogger? GetLogger
    {
        get
        {
            getLogger ??= LoggerFactoryContainer.Instance.LoggerFactory.GetLogger() as ILogger;
            return getLogger;
        }
    }

    public Func<DapperConnectionStringSettings, IDapperContext?>? CreateContext { get; set; }

    public void Dispose()
    {
        if (_contextCreator != null)
        {
            ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = _contextCreator;
            CreateContext = null;
        }
    }

    public event EventHandler<ValueEventArgs<IDapperContext>>? ContextCreated;

    public event EventHandler<CancelValueEventArgs<DapperConnectionStringSettings>>? CreatingConnection;

    public ValueEventArgs<IDapperContext> RaiseContextCreated(
        IDapperContext? dapperContext)
    {
        var valueEventArgs = new ValueEventArgs<IDapperContext>(dapperContext);
        ContextCreated?.Invoke(this, valueEventArgs);
        return valueEventArgs;
    }

    internal CancelValueEventArgs<DapperConnectionStringSettings> RaiseCreatingConnection(
        DapperConnectionStringSettings? connection)
    {
        var cancelValueEventArgs = new CancelValueEventArgs<DapperConnectionStringSettings>(connection);
        CreatingConnection?.Invoke(this, cancelValueEventArgs);
        return cancelValueEventArgs;
    }
}