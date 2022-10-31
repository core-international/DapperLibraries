using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace DapperLibrary.Extensions.BaseTypes;

/// <summary>
/// DbParameterExtension class.
/// </summary>
public static class DbParameterExtension
{
    /// <summary>
    /// Recycles the parameters.
    /// </summary>
    /// <param name="parameters">The parameters.</param>
    /// <returns></returns>
    public static IEnumerable<DbParameter?> RecycleParameters(this IEnumerable<DbParameter> parameters)
    {
        return parameters.Cast<ICloneable>().Select(x => x.Clone() as DbParameter).Where(x => x != null);
    }
}