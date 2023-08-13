using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace DapperLibrary.BaseTypes;

public static class DbParameterExtension
{
    public static IEnumerable<DbParameter?>? RecycleParameters(this IEnumerable<DbParameter?>? parameters)
    {
        return parameters?.Cast<ICloneable>().Where(x => x != null).Select(x => x.Clone() as DbParameter);
    }
}