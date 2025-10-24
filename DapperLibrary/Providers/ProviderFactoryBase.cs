using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Providers;

public abstract class ProviderFactoryBase : IProviderFactory
{
    internal readonly List<EventHandler<RowUpdatedEventArgs>> _delegates = new();
    internal readonly List<EventHandler<RowUpdatingEventArgs>> _updateingDelegates = new();

    public DbProviderFactory ClientFactory { get; protected set; }

    public ParameterModel ParameterModel { get; } = new();

    public IDatabaseModel DatabaseModel { get; set; } = new DatabaseModel();
    
    public Func<string, string?, string>? CreateTableAsSelect { get; set; }

    protected ProviderFactoryBase(DbProviderFactory clientFactory)
    {
        ClientFactory = clientFactory;
    }

    public DbParameter CreateParameter()
    {
        return ClientFactory.CreateParameter()!;
    }

    public virtual DbDataAdapter CreateDataAdapter()
    {
        return ClientFactory.CreateDataAdapter()!;
    }

    public bool AddPrefixInParameterName { get; set; } = true;

    public Type ProviderType => ClientFactory.GetType();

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

    public virtual string PrepareCommandParameters(IDatabaseModel databaseModel, IDbCommand dbCommand, string commandText, object?[] values)
    {
        dbCommand.CommandText = commandText;
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            var dbDataParameter = dbCommand.CreateParameter();
            var s = ParameterModel.AddIndex ? ParameterModel.ParameterName + index : string.Empty;
            dbDataParameter.ParameterName = $"{ParameterModel.ParameterPrefix}{s}";
            dbDataParameter.Value = value;
            dbCommand.Parameters.Add(dbDataParameter);
        }

        dbCommand.CommandText = string.Format(dbCommand.CommandText,
            dbCommand.Parameters.Cast<DbParameter>().Select(p => (object)p.ParameterName).ToArray());
        return dbCommand.CommandText;
    }

    protected abstract event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    protected abstract event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;
}