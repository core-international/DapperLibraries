using System.Data.Common;
using System.Data.SQLite;

namespace DapperLibrary.SQLite.DbContexts;

public class SQLiteClientFactory : DbProviderFactory
{
    public static readonly SQLiteClientFactory Instance = new SQLiteClientFactory();

    private SQLiteClientFactory()
    {
    }

    public override bool CanCreateDataSourceEnumerator => false;

    public override DbCommand CreateCommand()
    {
        return new SQLiteCommand();
    }

    public override DbCommandBuilder CreateCommandBuilder()
    {
        return new SQLiteCommandBuilder();
    }

    public override DbConnection CreateConnection()
    {
        return new SQLiteConnection();
    }

    public override DbConnectionStringBuilder CreateConnectionStringBuilder()
    {
        return new SQLiteConnectionStringBuilder();
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        return new SQLiteDataAdapter();
    }

    public override DbParameter CreateParameter()
    {
        return new SQLiteParameter();
    }
}