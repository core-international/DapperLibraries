using System;
using CoreLibrary.Model.EventArgs;

namespace DapperLibrary.Internals.Merge.Base;

internal abstract class MergeHelperEventBase<TItem>
{
    public void InvokeRowDeleted(object o, ValueEventArgs<TItem> valueEventArgs)
    {
        RowDeleted?.Invoke(o, valueEventArgs);
    }

    public void InvokeRowInserted(object o, ValueEventArgs<TItem> valueEventArgs)
    {
        RowInserted?.Invoke(o, valueEventArgs);
    }

    public void InvokeRowUpdated(object o, ValueEventArgs<TItem> valueEventArgs)
    {
        RowUpdated?.Invoke(o, valueEventArgs);
    }

    public virtual event EventHandler<ValueEventArgs<TItem>> RowDeleted;

    public virtual event EventHandler<ValueEventArgs<TItem>> RowInserted;

    public virtual event EventHandler<ValueEventArgs<TItem>> RowUpdated;
}