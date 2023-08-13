
#if NET40 || NET45 || NET461
using System.Data.SqlClient;

#else
using Microsoft.Data.SqlClient;
#endif

namespace DapperLibrary.MockSqlServer.Interfaces.SqlServer;

internal interface ILocalDb
{
    bool CreateDatabase(string? dbPathName);
    bool CreateDatabase(string dbName, string? dbFileName);
    bool DetachDatabase(string dbName, string? path);
    SqlConnection? GetLocalDb(string dbName, string dbFolder, bool deleteIfExists = false);

    bool AttachExistingDb { get; set; }
}