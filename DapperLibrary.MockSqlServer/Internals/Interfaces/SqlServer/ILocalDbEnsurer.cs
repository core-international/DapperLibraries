using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.MockSqlServer.Interfaces.SqlServer;

internal interface ILocalDbEnsurer
{
    string? DbPathName { get; }
    string ConnectionString { get; set; }

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb();

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb(string? databasePath);

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime, out string? databasePath);

    (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime, string databasePrefix,
        out string? databasePath);

    string SetConnectionString(string? databasePath);
}