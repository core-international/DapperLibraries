using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using DapperLibrary.Model;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext : IDapperOperations, IDisposable
{
    event CancelEventHandler? BeforeSaveTable;
    event EventHandler<CommandDumpArgs>? CommandDumped;
    event EventHandler? Disposed;

    IDapperOperations Operations { get; }

    ICustomConnection this[string connectionStringToRead] { get; }
    ISchema Schema { get; }

    int? CommandTimeout { get; set; }
    bool PauseExecution { get; set; }
    string ConnectionStringToRead { get; set; }
    IDatabaseModel DatabaseModel { get; }
    bool ThrowExceptions { get; set; }
    Exception? Exception { get; set; }
    IEnumerable<DbConnection> AllocatedConnections { get; }
    bool ConvertNamesToUpperCase { get; set; }
    CloseConnection CloseConnection { get; set; }
    DbTransaction BeginTransaction();
    void CloseConnectionAssociatedWithDataReader(DbDataReader firstDataReader);
    void CommitTransaction();
    void RollbackTransaction();
}