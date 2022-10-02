using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Providers;

/// <summary>
/// Class ProviderFactoryBase.
/// Implements the <see cref="IProviderFactory" />
/// </summary>
/// <seealso cref="IProviderFactory" />
public abstract class ProviderFactoryBase : IProviderFactory
{
    /// <summary>
    /// The delegates
    /// </summary>
    private readonly List<EventHandler<RowUpdatedEventArgs>> _delegates = new();
    /// <summary>
    /// The client factory
    /// </summary>
    protected DbProviderFactory ClientFactory;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProviderFactoryBase"/> class.
    /// </summary>
    /// <param name="clientFactory">The client factory.</param>
    public ProviderFactoryBase(DbProviderFactory clientFactory)
    {
        ClientFactory = clientFactory;
    }

    /// <summary>
    /// Returns a new instance of the provider's class that implements the
    /// <see cref="T:System.Data.Common.DbDataAdapter" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
    public virtual DbDataAdapter CreateDataAdapter()
    {
        return ClientFactory.CreateDataAdapter()!;
    }

    /// <summary>
    /// Returns a new instance of the provider's class that implements the
    /// <see cref="T:System.Data.Common.DbCommandBuilder" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbCommandBuilder" />.</returns>
    public DbCommandBuilder? CreateCommandBuilder()
    {
        return ClientFactory.CreateCommandBuilder();
    }

    /// <summary>
    /// Returns a new instance of the provider's class that implements the
    /// <see cref="T:System.Data.Common.DbConnection" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbConnection" />.</returns>
    public DbConnection? CreateConnection()
    {
        return ClientFactory.CreateConnection();
    }

    /// <summary>
    /// Occurs when a row is updated.
    /// </summary>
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

    /// <summary>
    /// Removes all events.
    /// </summary>
    public void RemoveAllEvents()
    {
        foreach (var eh in _delegates)
        {
            RealRowUpdated -= eh;
        }

        _delegates.Clear();
    }

    /// <summary>
    /// Occurs when [real row updated].
    /// </summary>
    protected abstract event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    /// <summary>
    /// Prepares the command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.String.</returns>
    public abstract string PrepareCommandParameters(IDbCommand dbCommand, string commandText, object[] values);
}