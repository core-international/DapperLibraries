using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class DbParameterExtension
{
    public static IEnumerable<DbParameter?>? RecycleParameters(this DbParameterCollection? parameters)
    {
        return parameters?.Cast<ICloneable>().Where(x => x != null).Select(x => 
            x.Clone() as DbParameter);
    }

    public static IEnumerable<DbParameter?>? RecycleParameters(this IEnumerable<DbParameter?>? parameters)
    {
        return parameters?.Cast<ICloneable>().Where(x => 
            x != null).Select(x => x.Clone() as DbParameter);
    }
}