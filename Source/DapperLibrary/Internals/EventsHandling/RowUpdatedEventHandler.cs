using System;
using System.Data.Common;

namespace DapperLibrary;

internal class RowUpdatedEventHandler
{
    private readonly EventHandler<RowUpdatedEventArgs> _rowUpdatedHandler;

    public RowUpdatedEventHandler(EventHandler<RowUpdatedEventArgs> rowUpdatedHandler)
    {
        _rowUpdatedHandler = rowUpdatedHandler;
    }

    public void Factory_RowUpdated(object sender, RowUpdatedEventArgs e)
    {
        _rowUpdatedHandler.Invoke(sender, e);
    }
}