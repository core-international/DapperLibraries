using System.Collections.Generic;
using System.Data;

namespace DapperLibrary.DbContexts;

internal interface ICommandBehaviorHelper 
{
    Dictionary<string, List<ConnectionWithDataReader>> Connections { get; }
    CommandBehavior CommandBehavior { get; set; }
}