using System;

namespace DapperLibrary.Model;

public class ConnectionStringEventArgs : EventArgs
{
    public ConnectionStringEventArgs(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public string ConnectionString { get; set; }
}