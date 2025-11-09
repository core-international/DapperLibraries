using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;

namespace DapperLibrary;

internal class DapperContextDefaultDisposeHandler(DapperContextFactoryInternal dapperContextFactory, string? connectionString)
{
    public void DapperContext_Disposed(object sender, EventArgs e)
    {
        var context = (IDapperContext)sender;
        dapperContextFactory.RemoveConnectionStringPatching(connectionString, context);
    }
}