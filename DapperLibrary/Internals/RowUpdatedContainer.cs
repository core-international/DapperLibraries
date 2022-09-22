using System;
using System.Data.Common;

namespace DapperLibrary.Internals;

internal class RowUpdatedContainer
{
    private readonly EventHandler<RowUpdatedEventArgs> _rowUpdatedHandler;

    public RowUpdatedContainer(EventHandler<RowUpdatedEventArgs> rowUpdatedHandler)
    {
        _rowUpdatedHandler = rowUpdatedHandler;
    }

    public void Factory_RowUpdated(object sender, RowUpdatedEventArgs e)
    {
        _rowUpdatedHandler.Invoke(sender, e);
    }
}