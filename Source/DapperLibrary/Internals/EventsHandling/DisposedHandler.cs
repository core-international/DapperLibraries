using System;
using DapperLibrary.Creation;

namespace DapperLibrary;

internal class DisposedHandler
{
    public DisposedHandler(IContextCreator? contextCreator)
    {
        Creator = contextCreator;
    }

    public IContextCreator? Creator { get; }

    public void Value_Disposed(object? sender, EventArgs e)
    {
        Creator?.Dispose();
    }

}