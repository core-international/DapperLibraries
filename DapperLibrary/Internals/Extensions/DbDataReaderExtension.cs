using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary;

internal static class DbDataReaderExtension
{
    public static void CloseDataReader(this DbDataReader? reader)
    {
        reader?.Close();

        List<Tuple> tuples;
        KeyValuePair<string, List<Tuple>> keyValuePair = default;
        Tuple? firstOrDefault = default;
        var dapperContext = DapperContext.Instances.FirstOrDefault(context =>
        {
            keyValuePair = ((IDapperContextInternal)context).CommandBehaviorHelper!.Connections.FirstOrDefault(c =>
            {
                firstOrDefault = c.Value.FirstOrDefault(t => t.Item2 == reader);
                return firstOrDefault != null;
            });
            tuples = keyValuePair.Value;
            return tuples != null;
        });
        if (dapperContext == null)
        {
            return;
        }

        var dapperContextCommandBehaviorContainer = ((IDapperContextInternal)dapperContext).CommandBehaviorHelper;
        var connection = dapperContextCommandBehaviorContainer!.Connections[keyValuePair.Key];
        connection.Remove(firstOrDefault!);
    }
}