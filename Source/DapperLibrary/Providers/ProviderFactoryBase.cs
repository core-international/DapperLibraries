using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using DapperLibrary.Data;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Model;

namespace DapperLibrary.Providers;

public abstract class ProviderFactoryBase : IProviderFactory
{
    internal readonly List<EventHandler<RowUpdatedEventArgs>> _delegates = new();
    internal readonly List<EventHandler<RowUpdatingEventArgs>> _updatingDelegates = new();

    public DbProviderFactory ClientFactory { get; protected set; }

    public IParameterModel ParameterModel { get; } = new ParameterModel();

    /// <remarks>
    /// Built on first access rather than in the constructor. Calling the abstract
    /// <see cref="CreateDatabaseModel" /> from the base constructor ran the derived override before
    /// the derived type's field initializers and constructor body, and before
    /// <see cref="ClientFactory" /> had been assigned, so any override that consulted either
    /// observed null.
    /// </remarks>
    public IDatabaseModel DatabaseModel
    {
        get => field ??= CreateDatabaseModel.Invoke();
        set;
    }

    public abstract Func<IDatabaseModel> CreateDatabaseModel { get; set; }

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

    public string ProviderTypeNamespace => ClientFactory.GetType().Namespace ?? throw new ArgumentNullException();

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
                _updatingDelegates.Add(value);
            }
        }
        remove
        {
            RealRowUpdating -= value;
            if (value != null)
            {
                _updatingDelegates.Remove(value);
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
        foreach (var eh in _updatingDelegates)
        {
            RealRowUpdating -= eh;
        }

        _updatingDelegates.Clear();
    }

    public virtual string PrepareCommandParameters(IDatabaseModel databaseModel, IDbCommand dbCommand,
        string commandText, object?[]? values)
    {
        var parameterNames = new List<string>();
        for (var index = 0; index < (values?.Length ?? 0); index++)
        {
            var value = values![index];
            var dbDataParameter = dbCommand.CreateParameter();

            // Without the index every parameter was named after the bare prefix, so a command with
            // more than one value produced duplicate parameter names.
            var suffix = ParameterModel.AddIndex
                ? ParameterModel.ParameterName + index
                : index.ToString(CultureInfo.InvariantCulture);
            dbDataParameter.ParameterName = $"{ParameterModel.ParameterPrefix}{suffix}";
            dbDataParameter.Value = value ?? DBNull.Value;
            dbCommand.Parameters.Add(dbDataParameter);
            parameterNames.Add(dbDataParameter.ParameterName);
        }

        dbCommand.CommandText = ReplacePositionalPlaceholders(commandText, parameterNames);
        return dbCommand.CommandText;
    }

    /// <summary>
    /// Substitutes <c>{0}</c>, <c>{1}</c>, ... with the generated parameter names.
    /// </summary>
    /// <remarks>
    /// This used to call <see cref="string.Format(string, object[])" /> over the raw command text,
    /// which threw <see cref="FormatException" /> on any SQL containing a literal brace - a JSON
    /// string literal, an ODBC escape such as <c>{fn NOW()}</c>, or a <c>FOR JSON</c> projection.
    /// Only well formed numeric placeholders within range are replaced; every other brace is left
    /// exactly as the caller wrote it.
    /// </remarks>
    private static string ReplacePositionalPlaceholders(string commandText, IList<string> parameterNames)
    {
        if (string.IsNullOrEmpty(commandText) || parameterNames.Count == 0)
        {
            return commandText;
        }

        return PositionalPlaceholder.Replace(commandText, match =>
        {
            var index = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            return index < parameterNames.Count ? parameterNames[index] : match.Value;
        });
    }

    private static readonly Regex PositionalPlaceholder = new(@"\{(\d+)\}");

    protected abstract event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    protected abstract event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;
}