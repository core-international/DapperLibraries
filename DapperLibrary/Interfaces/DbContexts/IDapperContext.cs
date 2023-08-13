using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts.Initialization;
using DapperLibrary.Configuration;
using DapperLibrary.Data;
using DapperLibrary.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext : IDisposable
{
    bool PauseExecution { get; set; }
    IRunner Runner { get; set; }
    IParameterUtility ParameterUtility { get; }
    DataAdapterInitializer DataAdapterInitializer { get; }
    CommandBehavior CommandBehavior { get; set; }
    EventHandler<ConnectionStringEventArgs>[] Handlers { get; }
    string ConnectionStringToRead { get; set; }
    IProviderFactory Factory { get; }
    ParameterModel ParameterModel { get; }
    Dictionary<string, List<Tuple<DbConnection, DbDataReader?>>> Connections { get; }
    DatabaseModel DatabaseModel { get; }
    bool DumpCommand { get; set; }
    bool ThrowExceptions { get; set; }
    DbTransaction? Transaction { get; }
    Exception? Exception { get; set; }
    IEnumerable<DbConnection> AllocatedConnections { get; }
    IConnectionStringHelper ConnectionString { get; }
    string? DbPathName { get; set; }
    bool ConvertNamesToUpperCase { get; set; }
    DataTable GetSchemaTable(string? tableName, out string cacheKey);
    event CancelEventHandler? BeforeSaveTable;
    void CloseConnectionAsSoonAsPossible();
    void CloseConnectionWhenDataReaderCloses();
    event EventHandler<CommandDumpArgs>? CommandDumped;
    DbConnection CreateConnection();
    DbConnection CreateConnection(string connectionStringName);
    DbTransaction BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
    event EventHandler? Disposed;
    string? GetConnectionString();
    string? GetConnectionString(string connectionStringName);
    event EventHandler<DbCommandEventArgs>? GetDeleteCommand;
    event EventHandler<DbCommandEventArgs>? GetInsertCommand;
    event EventHandler<DbCommandEventArgs>? GetUpdateCommand;
    event EventHandler<ConnectionStringEventArgs>? PatchConnectionString;
    void CloseConnectionAssociatedWithDataReader(DbDataReader firstDataReader);
}