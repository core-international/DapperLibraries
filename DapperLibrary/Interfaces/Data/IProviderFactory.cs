using System;
using System.Data.Common;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data;

public interface IProviderFactory
{
    DbCommandBuilder? CreateCommandBuilder();

    DbConnection? CreateConnection();

    DbParameter CreateParameter();

    DbDataAdapter? CreateDataAdapter();

    bool AddPrefixInParameterName { get; }

    DbProviderFactory ClientFactory { get; }

    public Type ProviderType { get; }

    DatabaseModel DatabaseModel { get; set; }

    Func<string, string?, string>? CreateTableAsSelect { get; set; }

    void RemoveAllEvents();

    event EventHandler<RowUpdatedEventArgs>? RowUpdated;

    event EventHandler<RowUpdatingEventArgs>? RowUpdating;
}