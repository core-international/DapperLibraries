using System;
using System.Collections.Generic;
using System.Data.Common;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Providers;

public abstract class ProviderFactoryBase : IProviderFactory
{
    private readonly List<EventHandler<RowUpdatedEventArgs>> _delegates = new();
    protected DbProviderFactory ClientFactory;

    public ProviderFactoryBase(DbProviderFactory clientFactory)
    {
        ClientFactory = clientFactory;
    }

    public virtual DbDataAdapter CreateDataAdapter()
    {
        return ClientFactory.CreateDataAdapter()!;
    }

    public DbCommandBuilder? CreateCommandBuilder()
    {
        return ClientFactory.CreateCommandBuilder();
    }

    public DbConnection? CreateConnection()
    {
        return ClientFactory.CreateConnection();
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

    protected abstract event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
}