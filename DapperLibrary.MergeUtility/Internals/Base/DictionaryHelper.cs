
using System.Collections.Generic;

namespace DapperLibrary.Internals.Base;

internal static class DictionaryHelper
{
    public static Dictionary<string, bool> ToDictionary(bool[] allowDbNulls, string[] fieldNames)
    {
        var allowDbNull = new Dictionary<string, bool>();
        for (var i = 0; i < fieldNames.Length; i++)
        {
            allowDbNull.Add(fieldNames[i], allowDbNulls[i]);
        }

        return allowDbNull;
    }
}