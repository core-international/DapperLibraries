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

    /// <summary>
    /// Whether disposing the context should close and dispose this connection. True for the
    /// connections the context opened itself; false for a connection the caller opened and handed
    /// over, which the caller goes on using after the context is gone.
    /// </summary>
    public bool OwnsConnection { get; set; } = true;
}