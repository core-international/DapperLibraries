using System.Collections.Generic;
using System.Linq;

namespace SpreadsheetLibrary.Extensions.BaseTypes;

public static class EnumerableCompatExtender
{
    public static IEnumerable<KeyValuePair<string, TValue?>>? Concat<TValue>(
        this IEnumerable<KeyValuePair<string, IEnumerable<KeyValuePair<string, TValue?>>>>? pairs)
    {
        if (pairs != null)
        {
            var toConcat = pairs.Select(CombineKeys).ToArray();
            var firstCsvFile = toConcat.FirstOrDefault();
            IEnumerable<KeyValuePair<string, TValue?>>? keyValuePairs = null;
            if (firstCsvFile != null)
            {
                keyValuePairs = firstCsvFile;
                for (var i = 1; i < toConcat.Length; i++)
                {
                    keyValuePairs = keyValuePairs
                        .Concat(pairs.Select(CombineKeys).ToArray()[i]);
                }
            }

            return keyValuePairs?.OrderBy(i => i.Key);
        }

        return null;
    }

    public static IEnumerable<KeyValuePair<string, TValue?>>? Concat<TValue>(
        this IEnumerable<KeyValuePair<string, Dictionary<string, TValue?>>>? pairs)
    {
        if (pairs != null)
        {
            var toConcat = pairs.Select(CombineKeys).ToArray();
            var firstCsvFile = toConcat.FirstOrDefault();
            IEnumerable<KeyValuePair<string, TValue?>>? keyValuePairs = null;
            if (firstCsvFile != null)
            {
                keyValuePairs = firstCsvFile;
                for (var i = 1; i < toConcat.Length; i++)
                {
                    keyValuePairs = keyValuePairs
                        .Concat(pairs.Select(CombineKeys).ToArray()[i]);
                }
            }

            return keyValuePairs?.OrderBy(i => i.Key);
        }

        return null;
    }

    private static IEnumerable<KeyValuePair<string, TValue?>> CombineKeys<TValue>(KeyValuePair<string, Dictionary<string, TValue?>> items)
    {
        return items.Value.Select(j => new KeyValuePair<string, TValue?>($"{items.Key}_{j.Key}", j.Value));
    }

    private static IEnumerable<KeyValuePair<string, TValue?>> CombineKeys<TValue>(KeyValuePair<string, IEnumerable<KeyValuePair<string, TValue?>>> items)
    {
        return items.Value.Select(j => new KeyValuePair<string, TValue?>($"{items.Key}_{j.Key}", j.Value));
    }

}