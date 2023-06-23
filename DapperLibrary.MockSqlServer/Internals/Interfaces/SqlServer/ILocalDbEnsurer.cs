
using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.MockSqlServer.Internals.Interfaces.SqlServer;

internal interface ILocalDbEnsurer
{
    string ConnectionString { get; set; }

    DapperContext EnsureLocalDb();

    DapperContext EnsureLocalDb(string databasePath);

    DapperContext EnsureLocalDb(DateTime dateTime, out string databasePath);

    DapperContext EnsureLocalDb(DateTime dateTime, string databasePrefix, out string databasePath);

    string SetConnectionString(string databasePath);
}