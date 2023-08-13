using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Helpers;

public class DisposedHelper
{
    public DisposedHelper(ContextCreator contextCreator)
    {
        Creator = contextCreator;
    }

    public ContextCreator Creator { get; }

    public void Value_Disposed(object sender, EventArgs e)
    {
        Creator.Dispose();
    }

}