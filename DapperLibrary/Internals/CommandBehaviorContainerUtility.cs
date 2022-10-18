using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
#if NET35
using Tuple = DapperLibrary.Model.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#else
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#endif

namespace DapperLibrary.Internals
{
    internal class CommandBehaviorContainerUtility
    {
        public static void AddConnectionDataReaderInCommandBehaviorContainer(DapperContext dapperContext,
            string connectionStringName, DbCommand dbCommand, DbDataReader dataReader)
        {
            var connectionsByConnectionString =
                dapperContext.CommandBehaviorContainer.FindConnectionsByConnectionString(connectionStringName);
            lock (dapperContext.Connections)
            {
                var firstOrDefault = connectionsByConnectionString.FirstOrDefault(i=>i.Item1==dbCommand.Connection);
                if (firstOrDefault != null)
                {
                    connectionsByConnectionString.Remove(firstOrDefault);
                }
                connectionsByConnectionString.Add(new Tuple(dbCommand.Connection, dataReader));
            }
        }
    }
}
