namespace DapperLibrary.DbContexts;

internal interface IDetachDatabase
{
    bool DetachDatabase(string dbName, string? path, bool useDocker);
}