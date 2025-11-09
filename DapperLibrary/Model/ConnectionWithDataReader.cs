using System.Data.Common;

namespace DapperLibrary;

public class ConnectionWithDataReader
{
    public ConnectionWithDataReader(DbConnection connection, string connectionString, DbDataReader? dataReader)
    {
        Connection = connection;
        ConnectionString = connectionString;
        DataReader = dataReader;
    }

    public DbConnection Connection { get; set; }
    public DbDataReader? DataReader { get; set; }
    public string ConnectionString { get; set; }
}