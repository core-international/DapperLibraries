using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Factory;

namespace DapperLibrary;

internal static class CommandBehaviorHelperExtension
{
    extension(Behavior behavior)
    {
        public void CloseConnectionOnDispose()
        {
            behavior.CommandBehavior = CommandBehavior.Default;
        }

        public void CloseConnectionOnReaderClose()
        {
            behavior.CommandBehavior = CommandBehavior.CloseConnection;
        }

        public List<ConnectionWithDataReader> FindConnectionsByConnectionString(string connectionStringName, string connectionString)
        {
            var firstOrDefault = behavior.Connections.ContainsKey(connectionStringName)
                ? behavior.Connections.FirstOrDefault(c =>
                    c.Key == connectionStringName && c.Value.All(v => v.ConnectionString == connectionString)).Value
                : null;
            if (firstOrDefault == null)
            {
                firstOrDefault = behavior.Connections.ContainsKey(connectionStringName)
                    ? behavior.Connections.FirstOrDefault(c =>
                        c.Key == connectionStringName).Value
                    : null;
                if (firstOrDefault != null)
                {
                    foreach (var connectionWithDataReader in firstOrDefault)
                    {
                        connectionWithDataReader.Connection.Close();
                    }
                    firstOrDefault.Clear();
                }
                else
                {
                    firstOrDefault = new List<ConnectionWithDataReader>();
                    if (string.IsNullOrEmpty(connectionStringName))
                    {
                        connectionStringName = DapperContextFactory.Instance.DefaultConnectionStringToRead;
                    }
                    if (firstOrDefault.Count > 0)
                    {
                        if (behavior.Connections.ContainsKey(connectionStringName))
                        {
                            behavior.Connections[connectionStringName].AddRange(firstOrDefault);
                        }
                        else
                        {
                            behavior.Connections.Add(connectionStringName, firstOrDefault);
                        }
                    }
                    else if (!behavior.Connections.ContainsKey(connectionStringName))
                    {
                        behavior.Connections.Add(connectionStringName, firstOrDefault);
                    }
                }
            }

            return firstOrDefault;
        }

        public DbConnection? GetConnectionsInConnectionBehaviorContainer(string connectionStringName,
            string connectionString,
            out List<ConnectionWithDataReader> connectionsByConnectionString)
        {
            connectionsByConnectionString = behavior.FindConnectionsByConnectionString(
                connectionStringName, connectionString);
            var connectionWithoutDataReader =
                connectionsByConnectionString.FirstOrDefault(c => c.DataReader == null || c.DataReader.IsClosed);
            DbConnection? connection = null;
            if (connectionWithoutDataReader != null)
            {
                lock (behavior.Connections)
                {
                    connectionsByConnectionString.Remove(connectionWithoutDataReader);
                    // The entry is re-wrapped to drop the finished reader, so every other fact it
                    // carried about the connection has to be carried over with it. Ownership in
                    // particular: losing it here would let disposal close a connection the caller
                    // lent to the context and is still using.
                    connectionsByConnectionString.Add(
                        new ConnectionWithDataReader(connectionWithoutDataReader.Connection, connectionString, null)
                        {
                            OwnsConnection = connectionWithoutDataReader.OwnsConnection
                        });
                }
                connection = connectionWithoutDataReader.Connection;
            }

            return connection;
        }
    }
}