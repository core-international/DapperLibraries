using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;

namespace DapperLibrary;

internal static class DbDataReaderExtension
{
    public static void CloseDataReader(this IDataReader? reader)
    {
        reader?.Close();

        List<ConnectionWithDataReader> tuples;
        KeyValuePair<string, List<ConnectionWithDataReader>> keyValuePair = default;
        ConnectionWithDataReader? firstOrDefault = null;
        var dapperContext = DapperContextFactory.Instance.DapperContexts.FirstOrDefault(context =>
        {
            keyValuePair = 
                ((DapperContext)context).Behavior.Connections.FirstOrDefault(
                    c =>
                        {
                            firstOrDefault = c.Value.FirstOrDefault(t => t.DataReader == reader);
                            return firstOrDefault != null;
                        });
            tuples = keyValuePair.Value;
            return tuples != null;
        });
        if (dapperContext == null)
        {
            return;
        }

        var dapperContextCommandBehaviorContainer = 
            ((DapperContext)dapperContext).Behavior;
        var connection = dapperContextCommandBehaviorContainer.Connections[keyValuePair.Key];
        if (firstOrDefault!.OwnsConnection)
        {
            connection.Remove(firstOrDefault);
        }
        else
        {
            // A borrowed connection stays tracked once its reader is done: the caller lent it for
            // the whole life of the context, and untracking it here would make the next operation
            // open a second connection to a database only this one can reach.
            firstOrDefault.DataReader = null;
        }
    }
}