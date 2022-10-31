using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
#if NET35
using Tuple = DapperLibrary.Model.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#else
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#endif

namespace DapperLibrary.Internals.Extensions.Access
{
    /// <summary>
    ///     DbDataReaderExtension class.
    /// </summary>
    internal static class DbDataReaderExtension
    {
        /// <summary>
        ///     Closes the data reader.
        /// </summary>
        /// <param name="reader">The reader.</param>
        public static void CloseDataReader(this DbDataReader reader)
        {
            reader.Close();

            List<Tuple> tuples;
            KeyValuePair<string, List<Tuple>> keyValuePair = default;
            Tuple? firstOrDefault = default;
            var dapperContext = DapperContext.Instances.FirstOrDefault(dc =>
            {
                keyValuePair = dc.CommandBehaviorContainer.Connections.FirstOrDefault(c =>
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

            var dapperContextCommandBehaviorContainer = dapperContext.CommandBehaviorContainer;
            var connection = dapperContextCommandBehaviorContainer.Connections[keyValuePair.Key];
            connection.Remove(firstOrDefault!);
        }
    }
}