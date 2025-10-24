using System.Collections.Generic;
using System.Data;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary.DbContexts;

internal interface ICommandBehaviorHelper 
{
    Dictionary<string, List<Tuple>> Connections { get; }
    CommandBehavior CommandBehavior { get; set; }
}