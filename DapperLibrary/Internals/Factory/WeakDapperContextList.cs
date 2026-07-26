using System;
using System.Collections;
using System.Collections.Generic;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Factory;

/// <summary>
/// The registry of live <see cref="IDapperContext" /> instances, held through
/// <see cref="WeakReference" /> so that a context which the caller forgot to dispose can still be
/// collected.
/// </summary>
/// <remarks>
/// A plain <c>List&lt;IDapperContext&gt;</c> hanging off the static
/// <see cref="DapperContextFactory.Instance" /> made every context that was ever constructed
/// permanently reachable: the list grew without bound, the contexts were never collected, and the
/// finalizer that is supposed to close abandoned connections could never run. Storing weak
/// references keeps the lookups in <c>DbDataReaderExtension</c> and <c>DbConnectionExtension</c>
/// working while letting the garbage collector reclaim abandoned contexts.
/// Dead entries are pruned lazily on enumeration and mutation.
/// </remarks>
internal sealed class WeakDapperContextList : IList<IDapperContext>
{
    private readonly List<WeakReference> _entries = new();
    private readonly object _lockObject = new();

    public int Count
    {
        get
        {
            lock (_lockObject)
            {
                Prune();
                return _entries.Count;
            }
        }
    }

    public bool IsReadOnly => false;

    public IDapperContext this[int index]
    {
        get
        {
            lock (_lockObject)
            {
                Prune();
                return (IDapperContext)_entries[index].Target!;
            }
        }
        set
        {
            lock (_lockObject)
            {
                Prune();
                _entries[index] = new WeakReference(value);
            }
        }
    }

    public void Add(IDapperContext item)
    {
        if (item == null)
        {
            return;
        }

        lock (_lockObject)
        {
            Prune();
            _entries.Add(new WeakReference(item));
        }
    }

    public void Clear()
    {
        lock (_lockObject)
        {
            _entries.Clear();
        }
    }

    public bool Contains(IDapperContext item)
    {
        return IndexOf(item) >= 0;
    }

    public void CopyTo(IDapperContext[] array, int arrayIndex)
    {
        Snapshot().CopyTo(array, arrayIndex);
    }

    public IEnumerator<IDapperContext> GetEnumerator()
    {
        // Enumerate a snapshot: callers such as DbConnectionExtension run LINQ over this list while
        // another thread may be disposing a context and removing itself.
        return Snapshot().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public int IndexOf(IDapperContext item)
    {
        lock (_lockObject)
        {
            Prune();
            for (var index = 0; index < _entries.Count; index++)
            {
                if (ReferenceEquals(_entries[index].Target, item))
                {
                    return index;
                }
            }

            return -1;
        }
    }

    public void Insert(int index, IDapperContext item)
    {
        lock (_lockObject)
        {
            Prune();
            _entries.Insert(index, new WeakReference(item));
        }
    }

    public bool Remove(IDapperContext item)
    {
        lock (_lockObject)
        {
            Prune();
            for (var index = 0; index < _entries.Count; index++)
            {
                if (ReferenceEquals(_entries[index].Target, item))
                {
                    _entries.RemoveAt(index);
                    return true;
                }
            }

            return false;
        }
    }

    public void RemoveAt(int index)
    {
        lock (_lockObject)
        {
            Prune();
            _entries.RemoveAt(index);
        }
    }

    private List<IDapperContext> Snapshot()
    {
        lock (_lockObject)
        {
            Prune();
            var alive = new List<IDapperContext>(_entries.Count);
            foreach (var entry in _entries)
            {
                if (entry.Target is IDapperContext context)
                {
                    alive.Add(context);
                }
            }

            return alive;
        }
    }

    /// <summary>Drops entries whose target has been collected. Caller must hold the lock.</summary>
    private void Prune()
    {
        for (var index = _entries.Count - 1; index >= 0; index--)
        {
            if (!_entries[index].IsAlive)
            {
                _entries.RemoveAt(index);
            }
        }
    }
}
