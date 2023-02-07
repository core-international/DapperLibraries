using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;

namespace DapperLibrary.Providers;

/// <summary>
///     Class ProviderFactoryBase.
///     Implements the <see cref="IProviderFactory" />
/// </summary>
/// <seealso cref="IProviderFactory" />
public abstract class ProviderFactoryBase : IProviderFactory
{
    /// <summary>
    ///     The delegates
    /// </summary>
    private readonly List<EventHandler<RowUpdatedEventArgs>> _delegates = new();
    private readonly List<EventHandler<RowUpdatingEventArgs>> _updateingDelegates = new();

    /// <summary>
    ///     The client factory
    /// </summary>
    protected DbProviderFactory ClientFactory;

    /// <summary>
    ///     Gets the instance.
    /// </summary>
    /// <value>The instance.</value>
    public ParameterModel ParameterModel { get; } = new();

    public DatabaseModel DatabaseModel { get; } = new DatabaseModel();


    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderFactoryBase" /> class.
    /// </summary>
    /// <param name="clientFactory">The client factory.</param>
    protected ProviderFactoryBase(DbProviderFactory clientFactory)
    {
        ClientFactory = clientFactory;
    }

    /// <summary>
    /// Creates the parameter.
    /// </summary>
    /// <returns></returns>
    public DbParameter CreateParameter()
    {
        return ClientFactory.CreateParameter()!;
    }

    /// <summary>
    ///     Returns a new instance of the provider's class that implements the
    ///     <see cref="T:System.Data.Common.DbDataAdapter" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
    public virtual DbDataAdapter CreateDataAdapter()
    {
        return ClientFactory.CreateDataAdapter()!;
    }

    /// <summary>
    /// Gets the type of the profider.
    /// </summary>
    /// <value>
    /// The type of the profider.
    /// </value>
    public Type ProfiderType => ClientFactory.GetType();

    /// <summary>
    ///     Returns a new instance of the provider's class that implements the
    ///     <see cref="T:System.Data.Common.DbCommandBuilder" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbCommandBuilder" />.</returns>
    public DbCommandBuilder? CreateCommandBuilder()
    {
        return ClientFactory.CreateCommandBuilder();
    }

    /// <summary>
    ///     Returns a new instance of the provider's class that implements the
    ///     <see cref="T:System.Data.Common.DbConnection" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbConnection" />.</returns>
    public DbConnection? CreateConnection()
    {
        return ClientFactory.CreateConnection();
    }

    /// <summary>
    ///     Occurs when a row is updated.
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

    public event EventHandler<RowUpdatingEventArgs>? RowUpdating
    {
        add
        {
            RealRowUpdating += value;
            if (value != null)
            {
                _updateingDelegates.Add(value);
            }
        }
        remove
        {
            RealRowUpdating -= value;
            if (value != null)
            {
                _updateingDelegates.Remove(value);
            }
        }
    }



    /// <summary>
    ///     Removes all events.
    /// </summary>
    public void RemoveAllEvents()
    {
        foreach (var eh in _delegates)
        {
            RealRowUpdated -= eh;
        }

        _delegates.Clear();
        foreach (var eh in _updateingDelegates)
        {
            RealRowUpdating -= eh;
        }

        _updateingDelegates.Clear();
    }

    /// <summary>
    /// Prepares the command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.String.</returns>
    public virtual string PrepareCommandParameters(IDbCommand dbCommand, string commandText, object[] values)
    {
        dbCommand.CommandText = commandText;
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            var dbDataParameter = dbCommand.CreateParameter();
            var s = ParameterModel.AddIndex ? "Par" + index : string.Empty;
            dbDataParameter.ParameterName = $"{ParameterModel.ParameterPrefix}{s}";
            dbDataParameter.Value = value;
            dbCommand.Parameters.Add(dbDataParameter);
        }

        dbCommand.CommandText = string.Format(dbCommand.CommandText,
            dbCommand.Parameters.Cast<DbParameter>().Select(p => (object)p.ParameterName).ToArray());
        return dbCommand.CommandText;
    }

    /// <summary>
    ///     Occurs when [real row updated].
    /// </summary>
    protected abstract event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    /// <summary>
    /// Occurs when [real row updating].
    /// </summary>
    protected abstract event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;
}