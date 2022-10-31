using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Model;
#if NET35
using Tuple = DapperLibrary.Model.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#else
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#endif

namespace DapperLibrary.Internals
{
    internal static class CommandBehaviorContainerExtension
    {
        public static void CloseConnectionOnDispose(this CommandBehaviorContainer commandBehaviorContainer)
        {
            commandBehaviorContainer.CommandBehavior = CommandBehavior.Default;
        }

        public static void CloseConnectionOnReaderClose(this CommandBehaviorContainer commandBehaviorContainer)
        {
            commandBehaviorContainer.CommandBehavior = CommandBehavior.CloseConnection;
        }

        public static List<Tuple> FindConnectionsByConnectionString(this CommandBehaviorContainer commandBehaviorContainer,
            string connectionStringName)
        {
            var firstOrDefault = commandBehaviorContainer.Connections.ContainsKey(connectionStringName)
                ? commandBehaviorContainer.Connections.FirstOrDefault(c => c.Key == connectionStringName).Value
                : null;
            if (firstOrDefault == null)
            {
                firstOrDefault = new List<Tuple>();
                commandBehaviorContainer.Connections.Add(connectionStringName, firstOrDefault);
            }

            return firstOrDefault;
        }

        public static DbConnection? GetConnectionsInConnectionBehaviorContainer(this CommandBehaviorContainer commandBehaviorContainer, string connectionStringName,
            out List<Tuple> connectionsByConnectionString)
        {
            connectionsByConnectionString = commandBehaviorContainer.FindConnectionsByConnectionString(connectionStringName);
            var connectionWithoutDataReader =
                connectionsByConnectionString.FirstOrDefault(c => c.Item2 == null || c.Item2.IsClosed);
            DbConnection? connection = null;
            if (connectionWithoutDataReader != null)
            {
                lock (commandBehaviorContainer.Connections)
                {
                    connectionsByConnectionString.Remove(connectionWithoutDataReader);
                    connectionsByConnectionString.Add(new Tuple(connectionWithoutDataReader.Item1, null));
                }
                connection = connectionWithoutDataReader.Item1;
            }

            return connection;
        }
    }
}
