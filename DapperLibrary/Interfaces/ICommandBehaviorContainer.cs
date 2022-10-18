using System.Collections.Generic;
using System.Data;
#if NET35
using Tuple = DapperLibrary.Model.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#else
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#endif

namespace DapperLibrary.Interfaces;

public interface ICommandBehaviorContainer
{
    Dictionary<string, List<Tuple>> Connections { get; }

    /// <summary>
    ///     Gets or sets the command behavior.
    /// </summary>
    /// <value>
    ///     The command behavior.
    /// </value>
    CommandBehavior CommandBehavior { get; set; }
}