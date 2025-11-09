using DapperLibrary.Model;
using System;
using System.Data.Common;

namespace DapperLibrary.Data;

public interface IProviderFactory
{
    Func<IDatabaseModel> CreateDatabaseModel { get; }

    DbCommandBuilder? CreateCommandBuilder();

    DbConnection? CreateConnection();

    DbParameter CreateParameter();

    DbDataAdapter? CreateDataAdapter();

    bool AddPrefixInParameterName { get; }

    DbProviderFactory ClientFactory { get; }

    public string ProviderTypeNamespace { get; }

    IDatabaseModel DatabaseModel { get; set; }

    Func<string, string?, string>? CreateTableAsSelect { get; set; }

    void RemoveAllEvents();

    event EventHandler<RowUpdatedEventArgs>? RowUpdated;

    event EventHandler<RowUpdatingEventArgs>? RowUpdating;
}