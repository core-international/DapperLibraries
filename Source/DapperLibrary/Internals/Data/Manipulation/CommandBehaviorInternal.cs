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
            connectionsByConnectionString.Add(new ConnectionWithDataReader(dbCommand.Connection, ((DapperContext)dapperContext).GetConnectionString(connectionStringName), dataReader));
        }
    }
}