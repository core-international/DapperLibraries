using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.MockSqlServer.Interfaces.SqlServer;

internal interface ILocalDbEnsurer
{
    event EventHandler Disposed;

    string? DbPathName { get; }
    
    string ConnectionString { get; set; }

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb(bool useDocker);

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb(string? databasePath, bool useDocker);

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime,
        bool useDocker, out string? databasePath);

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime, string databasePrefix,
        bool useDocker, out string? databasePath);

    string SetConnectionString(string? databasePath);
}