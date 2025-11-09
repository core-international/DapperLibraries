using DapperLibrary.DbContexts;
using System;
using DapperLibrary.Factory;

namespace DapperLibrary.Internals.DbContexts;

internal class ContextDisposedHandler(string connectionString)
{

    public void DataBase_Disposed(object? sender, EventArgs e)
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).RemoveConnectionStringPatching(connectionString, (IDapperContext)sender!);
    }
}