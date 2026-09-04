using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Manipulation;

internal class CommandBehaviorInternal
{
    public static void AddConnectionDataReaderInCommandBehaviorContainer(IDapperContext dapperContext,
        string connectionStringName, DbCommand dbCommand, DbDataReader? dataReader)
    {
        var connectionsByConnectionString =
            ((DapperContext)dapperContext).Behavior.
            FindConnectionsByConnectionString(connectionStringName, ((DapperContext)dapperContext).GetConnectionString(connectionStringName));
        lock (((DapperContext)dapperContext).Connections)
        {
            var firstOrDefault = connectionsByConnectionString.FirstOrDefault(i => 
                i.Connection == dbCommand.Connection);
            if (firstOrDefault != null)
            {
                connectionsByConnectionString.Remove(firstOrDefault);
            }

            // The entry is re-wrapped to attach the new reader, so everything else it recorded about
            // the connection has to be carried over. Ownership above all: a connection the caller
            // lent to the context must not silently become one the context closes.
            connectionsByConnectionString.Add(
                new ConnectionWithDataReader(dbCommand.Connection,
                    ((DapperContext)dapperContext).GetConnectionString(connectionStringName), dataReader)
                {
                    OwnsConnection = firstOrDefault?.OwnsConnection ?? true
                });
        }
    }
}