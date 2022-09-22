using System;
using System.Collections.Generic;
using System.Data.Common;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Providers;

public abstract class ProviderFactoryBase : IProviderFactory
{
    private readonly List<EventHandler<RowUpdatedEventArgs>> _delegates = new();
    protected DbProviderFactory _clientFactory;

    public ProviderFactoryBase(DbProviderFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public virtual DbDataAdapter CreateDataAdapter()
    {
        return _clientFactory.CreateDataAdapter()!;
    }

    public DbCommandBuilder? CreateCommandBuilder()
    {
        return _clientFactory.CreateCommandBuilder();
    }

    public DbConnection? CreateConnection()
    {
        return _clientFactory.CreateConnection();
    }

    public event EventHandler<RowUpdatedEventArgs>? RowUpdated
    {
        add
        {
            RealRowUpdated += value;
            if (value != null)
            {
                _delegates.Add(value);
            }
        }
        remove
        {
            RealRowUpdated -= value;
            if (value != null)
            {
                _delegates.Remove(value);
            }
        }
    }

    public void RemoveAllEvents()
    {
        foreach (var eh in _delegates)
        {
            RealRowUpdated -= eh;
        }

        _delegates.Clear();
    }

    protected virtual event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
}