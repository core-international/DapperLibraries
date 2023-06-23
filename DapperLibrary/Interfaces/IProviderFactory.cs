using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.Model;

namespace DapperLibrary.Interfaces;

public interface IProviderFactory
{
    DbCommandBuilder? CreateCommandBuilder();

    DbConnection? CreateConnection();

    DbParameter CreateParameter();

    DbDataAdapter? CreateDataAdapter();

    bool AddPrefixInParameterName { get; }

    DbProviderFactory ClientFactory { get; }

    public Type ProviderType { get; }

    DatabaseModel DatabaseModel { get; }

    Func<string, string, string> CreateTableAsSelect { get; set; }

    void RemoveAllEvents();

    event EventHandler<RowUpdatedEventArgs>? RowUpdated;

    event EventHandler<RowUpdatingEventArgs>? RowUpdating;
}