
using System;
using System.Collections.Generic;

namespace DapperLibrary.Base;

internal static class DictionaryHelper
{
    public static Dictionary<string, bool> ToDictionary(bool[] allowDbNulls, string[]? fieldNames)
    {
        var allowDbNull = new Dictionary<string, bool>();
        for (var i = 0; i < Math.Min(fieldNames?.Length??0, allowDbNulls.Length); i++)
        {
            allowDbNull.Add(fieldNames![i], allowDbNulls[i]);
        }

        return allowDbNull;
    }
}