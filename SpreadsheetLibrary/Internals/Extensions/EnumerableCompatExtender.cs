using System.Collections.Generic;
using System.Linq;
using SpreadsheetLibrary.Internals.Extensions;

namespace SpreadsheetLibrary.Internals.Extensions
{
    /// <summary>
    /// EnumerableCompatExtender class.
    /// </summary>
    internal static class EnumerableCompatExtender
    {
        /// <summary>
        /// Concats the specified pairs.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="pairs">The pairs.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Combines the keys.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="i">The i.</param>
        /// <returns></returns>
        private static IEnumerable<KeyValuePair<string, TValue?>> CombineKeys<TValue>(KeyValuePair<string, Dictionary<string, TValue?>> i)
        {
            return i.Value.Select(j => new KeyValuePair<string, TValue?>($"{i.Key}_{j.Key}", j.Value));
        }

    }
}