using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary.Data;

internal class CommandBehaviorHelper
{
    public static void AddConnectionDataReaderInCommandBehaviorContainer(IDapperContext dapperContext,
        string connectionStringName, DbCommand dbCommand, DbDataReader? dataReader)
    {
        var connectionsByConnectionString =
            ((IDapperContextInternal)dapperContext).CommandBehaviorHelper!.FindConnectionsByConnectionString(connectionStringName);
        lock (dapperContext.Connections)
        {
            var firstOrDefault = connectionsByConnectionString.FirstOrDefault(i => i.Item1 == dbCommand.Connection);
            if (firstOrDefault != null)
            {
                connectionsByConnectionString.Remove(firstOrDefault);
            }
            connectionsByConnectionString.Add(new Tuple(dbCommand.Connection, dataReader));
        }
    }
}