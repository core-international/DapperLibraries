#if NET40 || NET45 || NET461
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.MockSqlServer.Interfaces;

internal interface ILocalDb: IDetachDatabase
{
    event EventHandler Disposed;
    bool CreateDatabase(string? dbFileName, bool useDocker);
    bool CreateDatabase(string dbName, string? dbFileName, bool useDocker);
    SqlConnection? GetLocalDb(string dbName, string dbFolder, bool useDocker, bool deleteIfExists = false);

    bool AttachExistingDb { get; set; }
}