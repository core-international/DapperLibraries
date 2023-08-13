using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary;

internal static class CommandBehaviorHelperExtension
{
    public static void CloseConnectionOnDispose(this CommandBehaviorHandler commandBehaviorHelper)
    {
        commandBehaviorHelper.CommandBehavior = CommandBehavior.Default;
    }

    public static void CloseConnectionOnReaderClose(this CommandBehaviorHandler commandBehaviorHelper)
    {
        commandBehaviorHelper.CommandBehavior = CommandBehavior.CloseConnection;
    }

    public static List<Tuple> FindConnectionsByConnectionString(this CommandBehaviorHandler commandBehaviorHelper,
        string connectionStringName)
    {
        var firstOrDefault = commandBehaviorHelper.Connections.ContainsKey(connectionStringName)
            ? commandBehaviorHelper.Connections.FirstOrDefault(c => c.Key == connectionStringName).Value
            : null;
        if (firstOrDefault == null)
        {
            firstOrDefault = new List<Tuple>();
            commandBehaviorHelper.Connections.Add(connectionStringName, firstOrDefault);
        }

        return firstOrDefault;
    }

    public static DbConnection? GetConnectionsInConnectionBehaviorContainer(this CommandBehaviorHandler commandBehaviorHelper, string connectionStringName,
        out List<Tuple> connectionsByConnectionString)
    {
        connectionsByConnectionString = commandBehaviorHelper.FindConnectionsByConnectionString(connectionStringName);
        var connectionWithoutDataReader =
            connectionsByConnectionString.FirstOrDefault(c => c.Item2 == null || c.Item2.IsClosed);
        DbConnection? connection = null;
        if (connectionWithoutDataReader != null)
        {
            lock (commandBehaviorHelper.Connections)
            {
                connectionsByConnectionString.Remove(connectionWithoutDataReader);
                connectionsByConnectionString.Add(new Tuple(connectionWithoutDataReader.Item1, null));
            }
            connection = connectionWithoutDataReader.Item1;
        }

        return connection;
    }
}