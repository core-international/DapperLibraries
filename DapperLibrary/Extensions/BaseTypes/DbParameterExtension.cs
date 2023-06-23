using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace DapperLibrary.Extensions.BaseTypes;

public static class DbParameterExtension
{
    public static IEnumerable<DbParameter?> RecycleParameters(this IEnumerable<DbParameter> parameters)
    {
        return parameters.Cast<ICloneable>().Select(x => x.Clone() as DbParameter).Where(x => x != null);
    }
}