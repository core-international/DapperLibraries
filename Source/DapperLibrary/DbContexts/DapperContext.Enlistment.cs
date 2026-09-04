using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using DapperLibrary.Factory;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    /// <summary>
    /// Puts a connection the caller already owns into this context's tracked connections, so every
    /// operation this context runs goes through that connection instead of opening a second one to
    /// the same database.
    /// </summary>
    /// <param name="connection">The live connection. It may be open or closed; the operations open
    /// it on demand exactly as they would one the context created itself.</param>
    /// <param name="ownsConnection">Whether disposing this context should close and dispose the
    /// connection. Pass false - the usual case for a connection the caller created - to leave it
    /// open and usable after the context is gone.</param>
    /// <remarks>
    /// The entry is filed under <see cref="ConnectionStringToRead" /> and keyed by the connection
    /// string this context resolves for that name, not by the connection's own
    /// <see cref="DbConnection.ConnectionString" />. The lookup in
    /// <see cref="CreateConnection(string)" /> matches on the resolved string, and connection-string
    /// patching may make the two differ; filing it under the resolved string is what makes the
    /// connection findable.
    /// </remarks>
    internal void EnlistConnection(DbConnection connection, bool ownsConnection)
    {
        if (connection == null)
        {
            throw new ArgumentNullException(nameof(connection));
        }

        var connectionStringName = ConnectionStringToRead;
        if (string.IsNullOrEmpty(connectionStringName))
        {
            connectionStringName = DapperContextFactory.Instance.DefaultConnectionStringToRead;
        }

        var connectionString = GetConnectionString(connectionStringName);

        if (!ownsConnection)
        {
            // Not owning the connection has to mean more than "do not dispose it at the end":
            // under the default CommandBehavior.CloseConnection every reader closes the connection
            // as it finishes, which would shut the caller's connection after the first operation.
            // These two assignments are CloseConnection.AtDispose - nothing closes the connection
            // before the context is disposed, and Behavior.Dispose then leaves it alone because the
            // context does not own it. Callers who want something else can still set
            // CloseConnection afterwards.
            Behavior.CommandBehavior = CommandBehavior.Default;
            Behavior.KeepOpen = true;
        }

        lock (_lockObject)
        {
            if (!Behavior.Connections.ContainsKey(connectionStringName))
            {
                Behavior.Connections.Add(connectionStringName, new List<ConnectionWithDataReader>());
            }

            Behavior.Connections[connectionStringName].Add(
                new ConnectionWithDataReader(connection, connectionString, null)
                {
                    OwnsConnection = ownsConnection
                });
        }
    }
}
